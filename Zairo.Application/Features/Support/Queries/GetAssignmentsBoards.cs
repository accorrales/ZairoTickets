using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;

namespace Zairo.Application.Features.Support.Queries;

// ==== Admin ====
public sealed record GetAdminBoardQuery() : IRequest<AdminBoardDto>;

public sealed class GetAdminBoardHandler : IRequestHandler<GetAdminBoardQuery, AdminBoardDto>
{
    private readonly ITicketReadRepository _read;
    private readonly ITechDirectory _techs;

    public GetAdminBoardHandler(ITicketReadRepository read, ITechDirectory techs)
    { _read = read; _techs = techs; }

    public async Task<AdminBoardDto> Handle(GetAdminBoardQuery request, CancellationToken ct)
    {
        var list = await _read.ListAssignedAsync(ct);
        var techDirectory = (await _techs.GetTechniciansAsync(ct))
            .ToDictionary(t => t.Id, t => t.Display);

        var columns = new Dictionary<Guid, TechColumnDto>();

        foreach (var t in list)
        {
            var techId = t.Asignaciones.OrderBy(a => a.FechaAsignacion).Last().TecnicoId; // actual
            var techName = techDirectory.TryGetValue(techId, out var d) ? d : techId.ToString();

            if (!columns.TryGetValue(techId, out var col))
            {
                col = new TechColumnDto(techId, techName, new());
                columns[techId] = col;
            }

            var day = DateOnly.FromDateTime(t.FechaCreacion.ToLocalTime().Date);
            if (!col.PorDia.TryGetValue(day, out var cards))
            {
                cards = new List<AssignmentCardDto>();
                col.PorDia[day] = cards;
            }

            var remain = t.SlaResolucionDeadline - DateTimeOffset.UtcNow;
            if (remain < TimeSpan.Zero) remain = TimeSpan.Zero;
            string txt = (remain.Days > 0 ? $"{remain.Days}d " : "") + $"{remain.Hours:00}:{remain.Minutes:00}";

            cards.Add(new AssignmentCardDto(
                t.Id, t.Titulo, t.Categoria.Nombre, t.Estado, t.SlaResolucionDeadline, txt));
        }

        return new AdminBoardDto(columns);
    }
}

// ==== Técnico ====
public sealed record GetMyBoardQuery(Guid TechId) : IRequest<MyBoardDto>;

public sealed class GetMyBoardHandler : IRequestHandler<GetMyBoardQuery, MyBoardDto>
{
    private readonly ITicketReadRepository _read;
    public GetMyBoardHandler(ITicketReadRepository read) => _read = read;

    public async Task<MyBoardDto> Handle(GetMyBoardQuery request, CancellationToken ct)
    {
        var list = await _read.ListAssignedForTechAsync(request.TechId, ct);
        var porDia = new Dictionary<DateOnly, List<AssignmentCardDto>>();

        foreach (var t in list)
        {
            var day = DateOnly.FromDateTime(t.FechaCreacion.ToLocalTime().Date);
            if (!porDia.TryGetValue(day, out var cards))
            {
                cards = new List<AssignmentCardDto>();
                porDia[day] = cards;
            }

            var remain = t.SlaResolucionDeadline - DateTimeOffset.UtcNow;
            if (remain < TimeSpan.Zero) remain = TimeSpan.Zero;
            string txt = (remain.Days > 0 ? $"{remain.Days}d " : "") + $"{remain.Hours:00}:{remain.Minutes:00}";

            cards.Add(new AssignmentCardDto(
                t.Id, t.Titulo, t.Categoria.Nombre, t.Estado, t.SlaResolucionDeadline, txt));
        }

        return new MyBoardDto(porDia);
    }
}
