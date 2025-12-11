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

public sealed record CreateSupportTicketCommand(Guid ClienteId, SupportTicketCreateDto Data) : IRequest<Guid>;

public sealed class CreateSupportTicketHandler : IRequestHandler<CreateSupportTicketCommand, Guid>
{
    private readonly ISupportCategoryReadRepository _cats;
    private readonly ITicketWriteRepository _write;
    private readonly INotificationWriteRepository _notify;

    public CreateSupportTicketHandler(
        ISupportCategoryReadRepository cats,
        ITicketWriteRepository write,
        INotificationWriteRepository notify)
    {
        _cats = cats;
        _write = write;
        _notify = notify;
    }

    public async Task<Guid> Handle(CreateSupportTicketCommand request, CancellationToken ct)
    {
        var dto = request.Data;

        // 1) SLA desde la categoría
        var sla = await _cats.GetSlaByCategoryIdAsync(dto.CategoriaId, ct)
                 ?? throw new InvalidOperationException("La categoría seleccionada no tiene un SLA definido.");

        var now = DateTimeOffset.UtcNow;

        // 2) Entidad Ticket
        var t = new SupportTicket
        {
            Id = Guid.NewGuid(),
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            ClienteId = request.ClienteId,
            CategoriaId = dto.CategoriaId,
            Prioridad = dto.Prioridad,
            Estado = SupportTicketStatus.Pendiente,
            FechaCreacion = now,
            SlaRespuestaDeadline = now.AddHours(sla.HorasRespuesta),
            SlaResolucionDeadline = now.AddHours(sla.HorasResolucion)
        };

        // 3) Historial inicial
        var h0 = new SupportTicketHistory
        {
            Id = Guid.NewGuid(),
            Ticket = t,
            UsuarioId = request.ClienteId,
            Estado = SupportTicketStatus.Pendiente,
            Observacion = "Ticket creado por el cliente."
        };
        t.Historial.Add(h0);

        // 4) Adjuntos (opcional) – se asocian también al historial inicial
        foreach (var url in dto.AdjuntosUrls ?? Enumerable.Empty<string>())
        {
            var a = new SupportTicketAttachment
            {
                Id = Guid.NewGuid(),
                Ticket = t,
                History = h0,
                Url = url,
                Fecha = now
            };
            t.Adjuntos.Add(a);
            h0.Adjuntos.Add(a);
        }

        await _write.AddAsync(t, ct);
        await _write.SaveChangesAsync(ct);

        // 5) Notificación al cliente (registro en sistema)
        await _notify.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            UsuarioId = request.ClienteId,
            Tipo = "TicketCreado",
            Mensaje = $"Tu ticket “{t.Titulo}” fue creado.",
            Link = $"/SupportTickets/Details/{t.Id}",
            Fecha = now,
            Estado = NotificationState.Pendiente
        }, ct);
        await _notify.SaveChangesAsync(ct);

        return t.Id;
    }
}
