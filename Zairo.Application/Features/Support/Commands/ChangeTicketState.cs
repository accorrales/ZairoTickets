using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Features.Support.Commands;

public sealed record ChangeTicketStateCommand(Guid ActorUserId, bool ActorEsTecnico, bool ActorEsAdmin, bool ActorEsClienteDelTicket, SupportStateChangeDto Data) : IRequest<bool>;

public sealed class ChangeTicketStateHandler : IRequestHandler<ChangeTicketStateCommand, bool>
{
    private readonly ITicketReadRepository _read;
    private readonly ITicketWriteRepository _write;
    private readonly INotificationWriteRepository _notify;

    public ChangeTicketStateHandler(
        ITicketReadRepository read,
        ITicketWriteRepository write,
        INotificationWriteRepository notify)
    {
        _read = read; _write = write; _notify = notify;
    }

    public async Task<bool> Handle(ChangeTicketStateCommand request, CancellationToken ct)
    {
        var dto = request.Data;
        var t = await _read.GetByIdAsync(dto.TicketId, ct);
        if (t is null) return false;

        // Validación de transición simple (Pendiente → Asignado → EnProceso → Resuelto → Cerrado)
        bool EsTransicionValida(SupportTicketStatus from, SupportTicketStatus to) => (from, to) switch
        {
            (SupportTicketStatus.Pendiente, SupportTicketStatus.Asignado) => true,
            (SupportTicketStatus.Asignado, SupportTicketStatus.EnProceso) => true,
            (SupportTicketStatus.EnProceso, SupportTicketStatus.Resuelto) => true,
            (SupportTicketStatus.Resuelto, SupportTicketStatus.Cerrado) => true,
            _ => false
        };

        if (!EsTransicionValida(t.Estado, dto.NuevoEstado))
            throw new InvalidOperationException($"Transición no permitida: {t.Estado} → {dto.NuevoEstado}");

        // Reglas por rol:
        // - Solo TÉCNICOS pueden poner EnProceso o Resuelto (según enunciado).
        if ((dto.NuevoEstado is SupportTicketStatus.EnProceso or SupportTicketStatus.Resuelto) && !request.ActorEsTecnico)
            throw new InvalidOperationException("Solo los técnicos pueden cambiar a 'En Proceso' o 'Resuelto'.");

        // - Solo CLIENTE o ADMIN pueden cerrar
        if (dto.NuevoEstado is SupportTicketStatus.Cerrado && !(request.ActorEsAdmin || request.ActorEsClienteDelTicket))
            throw new InvalidOperationException("Solo el cliente o un administrador pueden cerrar el ticket.");

        var now = DateTimeOffset.UtcNow;

        // Historial del cambio
        var h = new SupportTicketHistory
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            Ticket = t,
            UsuarioId = request.ActorUserId,
            Estado = dto.NuevoEstado,
            Observacion = dto.Observacion,
            Fecha = now
        };

        // Adjuntos ligados a este evento de historial
        foreach (var url in dto.AdjuntosUrls ?? Enumerable.Empty<string>())
        {
            var a = new SupportTicketAttachment
            {
                Id = Guid.NewGuid(),
                TicketId = t.Id,
                Ticket = t,
                History = h,
                Url = url,
                Fecha = now
            };
            t.Adjuntos.Add(a);
            h.Adjuntos.Add(a);
        }

        // Cambiar estado
        t.Estado = dto.NuevoEstado;

        // Si cierra → calcular SLAs y fecha de cierre
        if (dto.NuevoEstado == SupportTicketStatus.Cerrado)
        {
            t.FechaCierre = now;

            // Cumplimiento de respuesta: primera respuesta (primer historial con estado != Pendiente)
            var firstResponse = t.Historial
                .Concat(new[] { h }) // incluir el actual
                .Where(x => x.Estado != SupportTicketStatus.Pendiente)
                .OrderBy(x => x.Fecha)
                .FirstOrDefault();

            t.CumplioSlaRespuesta = firstResponse is not null && firstResponse.Fecha <= t.SlaRespuestaDeadline;
            t.CumplioSlaResolucion = t.FechaCierre <= t.SlaResolucionDeadline;
        }

        await _write.AddHistoryAsync(h, ct);
        await _write.UpdateAsync(t, ct);
        await _write.SaveChangesAsync(ct);

        // Notificación al cliente
        await _notify.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            UsuarioId = t.ClienteId,
            Tipo = "TicketEstado",
            Mensaje = $"Tu ticket “{t.Titulo}” cambió a {t.Estado}.",
            Link = $"/SupportTickets/Details/{t.Id}",
            Fecha = now,
            Estado = NotificationState.Pendiente
        }, ct);
        await _notify.SaveChangesAsync(ct);

        return true;
    }
}
