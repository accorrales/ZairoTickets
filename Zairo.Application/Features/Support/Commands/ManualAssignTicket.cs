using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Features.Support.Commands;

public sealed record ManualAssignTicketCommand(Guid TicketId, Guid TecnicoId, Guid ActorUserId, string? Justificacion) : IRequest<bool>;

public sealed class ManualAssignTicketHandler : IRequestHandler<ManualAssignTicketCommand, bool>
{
    private readonly ITicketReadRepository _read;
    private readonly ITicketWriteRepository _write;
    private readonly ISupportCategoryReadRepository _cats;
    private readonly ISpecialtyReadRepository _spec;
    private readonly INotificationWriteRepository _notify;

    public ManualAssignTicketHandler(
        ITicketReadRepository read,
        ITicketWriteRepository write,
        ISupportCategoryReadRepository cats,
        ISpecialtyReadRepository spec,
        INotificationWriteRepository notify)
    {
        _read = read; _write = write; _cats = cats; _spec = spec; _notify = notify;
    }

    public async Task<bool> Handle(ManualAssignTicketCommand r, CancellationToken ct)
    {
        var t = await _read.GetByIdAsync(r.TicketId, ct) ?? throw new InvalidOperationException("Ticket no existe.");
        if (t.Estado != SupportTicketStatus.Pendiente && t.Estado != SupportTicketStatus.Asignado)
            throw new InvalidOperationException("El ticket no admite asignación en su estado actual.");

        // Validar especialidad: técnico debe tener al menos una especialidad de la categoría
        var catSpecs = await _cats.GetSpecialtiesByCategoryAsync(t.CategoriaId, ct);
        var techSpecs = await _spec.GetUserSpecialtiesAsync(r.TecnicoId, ct);
        var match = catSpecs.Select(s => s.Id).Intersect(techSpecs.Select(s => s.Id)).Any();
        if (!match)
            throw new InvalidOperationException("El técnico no tiene la especialidad requerida para esta categoría.");

        // Registrar asignación + historial + estado
        var now = DateTimeOffset.UtcNow;

        await _write.AddAssignmentAsync(new SupportTicketAssignment
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            TecnicoId = r.TecnicoId,
            Metodo = SupportAssignMethod.Manual,
            FechaAsignacion = now,
            Justificacion = r.Justificacion
        }, ct);

        t.Estado = SupportTicketStatus.Asignado;

        await _write.AddHistoryAsync(new SupportTicketHistory
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            UsuarioId = r.ActorUserId,
            Estado = SupportTicketStatus.Asignado,
            Observacion = string.IsNullOrWhiteSpace(r.Justificacion) ? "Asignación manual." : r.Justificacion,
            Fecha = now
        }, ct);

        await _write.UpdateAsync(t, ct);
        await _write.SaveChangesAsync(ct);

        // Notificar al técnico
        await _notify.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            UsuarioId = r.TecnicoId,
            Tipo = "TicketAsignado",
            Mensaje = $"Se te asignó el ticket \"{t.Titulo}\".",
            Link = $"/SupportTickets/Details/{t.Id}",
            Fecha = now,
            Estado = NotificationState.Pendiente
        }, ct);
        await _notify.SaveChangesAsync(ct);

        return true;
    }
}
