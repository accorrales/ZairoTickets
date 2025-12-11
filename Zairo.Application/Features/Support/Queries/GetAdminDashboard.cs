using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Entities.Support;
using Microsoft.EntityFrameworkCore;

public sealed record GetAdminDashboardQuery() : IRequest<AdminDashboardDto>;

public sealed class GetAdminDashboard
    : IRequestHandler<GetAdminDashboardQuery, AdminDashboardDto>
{
    private readonly IQueryDb _db;
    private readonly ITechDirectory _techs;

    public GetAdminDashboard(IQueryDb db, ITechDirectory techs)
    {
        _db = db;
        _techs = techs;
    }

    public async Task<AdminDashboardDto> Handle(GetAdminDashboardQuery request, CancellationToken ct)
    {
        // 1) Tickets por estado
        var porEstado = await _db.SupportTickets
            .AsNoTracking()
            .GroupBy(t => t.Estado)
            .Select(g => new StatusCountDto(g.Key.ToString(), g.Count()))
            .ToListAsync(ct);

        // 2) Creados por mes (últimos 12)
        var desde = DateTimeOffset.UtcNow.AddMonths(-11);

        var porMes = (await _db.SupportTickets
                .Where(t => t.FechaCreacion >= desde)
                .GroupBy(t => new { t.FechaCreacion.Year, t.FechaCreacion.Month })
                .Select(g => new MonthCountDto(
                    g.Key.Year,
                    g.Key.Month,
                    g.Count()              // 👈 nada de AsQueryable()
                ))
                .ToListAsync(ct))           // 👈 materializamos primero
            .OrderBy(x => x.Year)           // 👈 ordenamos en memoria
            .ThenBy(x => x.Month)
            .ToList();

        // 3) Promedio de valoraciones (1..5)
        var promedioVal = await _db.SupportTicketRatings
            .AsNoTracking()
            .Select(r => (double?)r.Puntaje)
            .AverageAsync(ct) ?? 0d;

        // 4) Cumplimiento SLA (sobre cerrados)
        var cerradosQ = _db.SupportTickets
            .AsNoTracking()
            .Where(t => t.Estado == SupportTicketStatus.Cerrado);

        var totalCerrados = await cerradosQ.CountAsync(ct);
        var respOk = await cerradosQ.CountAsync(t => t.CumplioSlaRespuesta == true, ct);
        var resOk = await cerradosQ.CountAsync(t => t.CumplioSlaResolucion == true, ct);

        double pctResp = totalCerrados == 0 ? 0 : respOk * 100.0 / totalCerrados;
        double pctRes = totalCerrados == 0 ? 0 : resOk * 100.0 / totalCerrados;

        // 5) Ranking de técnicos (última asignación por ticket)
        var asignados = await _db.SupportTickets
            .AsNoTracking()
            .Where(t => t.Asignaciones.Any())
            .Select(t => new
            {
                TechId = t.Asignaciones
                         .OrderByDescending(a => a.FechaAsignacion)
                         .Select(a => a.TecnicoId)
                         .FirstOrDefault(),          // traducible
                t.Estado,
                t.CumplioSlaResolucion
            })
            .ToListAsync(ct);

        var rankingAgg = asignados
            .GroupBy(x => x.TechId)
            .Select(g => new
            {
                TechId = g.Key,
                Abiertos = g.Count(x => x.Estado != SupportTicketStatus.Cerrado),
                Resueltos = g.Count(x => x.Estado == SupportTicketStatus.Cerrado),
                SlaOk = g.Count(x => x.CumplioSlaResolucion == true)
            })
            .ToList();

        var techMap = (await _techs.GetTechniciansAsync(ct))
            .ToDictionary(t => t.Id, t => t.Display);

        var ranking = rankingAgg
            .Select(r => new TechKpiDto(
                techMap.TryGetValue(r.TechId, out var name) ? name : r.TechId.ToString(),
                r.Abiertos,
                r.Resueltos,
                r.Resueltos == 0 ? 0 : r.SlaOk * 100.0 / r.Resueltos
            ))
            .OrderByDescending(x => x.SlaResolucionOkPct)
            .ToList();

        // 6) Categorías con más incumplimientos de SLA de resolución
        var catsBad = await _db.SupportTickets
            .AsNoTracking()
            .Where(t => t.CumplioSlaResolucion == false)
            .GroupBy(t => t.CategoriaId)                          // agrupar por FK (no navegación)
            .Select(g => new { g.Key, Cant = g.Count() })
            .OrderByDescending(x => x.Cant)
            .Take(10)
            .Join(
               _db.SupportCategories.AsNoTracking()
               .Select(c => new { c.Id, c.Nombre }),
               g => g.Key,
               c => c.Id,
               (g, c) => new StatusCountDto(c.Nombre, g.Cant)
            )
            .ToListAsync(ct);

        return new AdminDashboardDto(porEstado, porMes, promedioVal, pctResp, pctRes, ranking, catsBad);
    }
}