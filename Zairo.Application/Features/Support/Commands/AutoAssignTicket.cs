using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Features.Support.Commands;

public sealed record AutoAssignTicketCommand(Guid TicketId, Guid ActorUserId) : IRequest<Guid?>; // retorna TecnicoId asignado

public sealed class AutoAssignTicketHandler : IRequestHandler<AutoAssignTicketCommand, Guid?>
{
    private readonly ITicketReadRepository _read;
    private readonly ITicketWriteRepository _write;
    private readonly ISupportCategoryReadRepository _cats;
    private readonly ISpecialtyReadRepository _spec;
    private readonly ITechDirectory _techs;
    private readonly INotificationWriteRepository _notify;

    public AutoAssignTicketHandler(
        ITicketReadRepository read,
        ITicketWriteRepository write,
        ISupportCategoryReadRepository cats,
        ISpecialtyReadRepository spec,
        ITechDirectory techs,
        INotificationWriteRepository notify)
    {
        _read = read; _write = write; _cats = cats; _spec = spec; _techs = techs; _notify = notify;
    }

    public async Task<Guid?> Handle(AutoAssignTicketCommand r, CancellationToken ct)
    {
        var t = await _read.GetByIdAsync(r.TicketId, ct) ?? throw new InvalidOperationException("Ticket no existe.");
        if (t.Estado != SupportTicketStatus.Pendiente)
            throw new InvalidOperationException("Solo tickets pendientes pueden ser autoasignados.");

        // Urgencia: prioridad*1000 - tiempoRestanteSLA(min)
        static int PriWeight(SupportTicketPriority p) => p switch
        {
            SupportTicketPriority.Baja => 1,
            SupportTicketPriority.Media => 2,
            SupportTicketPriority.Alta => 3,
            SupportTicketPriority.Critica => 4,
            _ => 1
        };
        var now = DateTimeOffset.UtcNow;
        var remainingMin = (int)Math.Max(0, (t.SlaResolucionDeadline - now).TotalMinutes);
        var score = PriWeight(t.Prioridad) * 1000 - remainingMin;

        // Candidatos: técnicos con especialidad que intersecta con categoría
        var catSpecs = (await _cats.GetSpecialtiesByCategoryAsync(t.CategoriaId, ct)).Select(s => s.Id).ToHashSet();

        var techList = await _techs.GetTechniciansAsync(ct);
        var candidates = new List<(Guid TechId, int Load)>();

        foreach (var tech in techList)
        {
            var specIds = (await _spec.GetUserSpecialtiesAsync(tech.Id, ct)).Select(s => s.Id).ToHashSet();
            if (!specIds.Overlaps(catSpecs)) continue; // no cumple especialidad

            var load = await _spec.GetOpenAssignmentsCountAsync(tech.Id, ct);
            candidates.Add((tech.Id, load));
        }

        if (!candidates.Any())
            return null; // no hay técnico compatible

        // Selección: menor carga; empate → cualquiera (podrías usar score como tie-breaker junto con fecha)
        var best = candidates.OrderBy(c => c.Load).ThenBy(c => c.TechId).First();

        // Registrar asignación
        var now2 = DateTimeOffset.UtcNow;
        await _write.AddAssignmentAsync(new SupportTicketAssignment
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            TecnicoId = best.TechId,
            Metodo = SupportAssignMethod.Automatico,
            FechaAsignacion = now2,
            Justificacion = $"Auto-triage score={score}, carga={best.Load}"
        }, ct);

        t.Estado = SupportTicketStatus.Asignado;

        await _write.AddHistoryAsync(new SupportTicketHistory
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            UsuarioId = r.ActorUserId,
            Estado = SupportTicketStatus.Asignado,
            Observacion = "Asignación automática.",
            Fecha = now2
        }, ct);

        await _write.UpdateAsync(t, ct);
        await _write.SaveChangesAsync(ct);

        // Notificar al técnico
        await _notify.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            UsuarioId = best.TechId,
            Tipo = "TicketAsignado",
            Mensaje = $"Se te asignó automáticamente el ticket \"{t.Titulo}\".",
            Link = $"/SupportTickets/Details/{t.Id}",
            Fecha = now2,
            Estado = NotificationState.Pendiente
        }, ct);
        await _notify.SaveChangesAsync(ct);

        return best.TechId;
    }
}
