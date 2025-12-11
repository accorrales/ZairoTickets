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
public sealed record CreateRatingCommand(Guid ActorUserId, SupportRatingCreateDto Data) : IRequest<bool>;

public sealed class CreateRatingHandler : IRequestHandler<CreateRatingCommand, bool>
{
    private readonly ITicketReadRepository _tickets;
    private readonly IRatingReadRepository _rRead;
    private readonly IRatingWriteRepository _rWrite;
    private readonly INotificationWriteRepository _notify;

    public CreateRatingHandler(
        ITicketReadRepository tickets,
        IRatingReadRepository rRead,
        IRatingWriteRepository rWrite,
        INotificationWriteRepository notify)
    {
        _tickets = tickets; _rRead = rRead; _rWrite = rWrite; _notify = notify;
    }

    public async Task<bool> Handle(CreateRatingCommand request, CancellationToken ct)
    {
        var dto = request.Data;
        var t = await _tickets.GetByIdAsync(dto.TicketId, ct) ?? throw new InvalidOperationException("Ticket no existe.");

        // Validaciones de negocio
        if (t.Estado != SupportTicketStatus.Cerrado)
            throw new InvalidOperationException("Solo se puede valorar tickets cerrados.");

        if (t.ClienteId != request.ActorUserId)
            throw new InvalidOperationException("Solo el cliente que creó el ticket puede valorarlo.");

        if (t.Valoracion is not null || await _rRead.GetByTicketIdAsync(t.Id, ct) is not null)
            throw new InvalidOperationException("Este ticket ya tiene una valoración.");

        var rating = new SupportTicketRating
        {
            Id = Guid.NewGuid(),
            TicketId = t.Id,
            Ticket = t,
            ClienteId = request.ActorUserId,
            Puntaje = dto.Puntaje,
            Comentario = string.IsNullOrWhiteSpace(dto.Comentario) ? null : dto.Comentario.Trim(),
            Fecha = DateTimeOffset.UtcNow
        };

        await _rWrite.AddAsync(rating, ct);
        await _rWrite.SaveChangesAsync(ct);

        // Notificación (opcional): a admin o técnico asignado
        var techId = t.Asignaciones.OrderBy(a => a.FechaAsignacion).LastOrDefault()?.TecnicoId;
        if (techId != null)
        {
            await _notify.AddAsync(new Notification
            {
                Id = Guid.NewGuid(),
                UsuarioId = techId.Value,
                Tipo = "TicketValorado",
                Mensaje = $"El ticket \"{t.Titulo}\" fue valorado con {rating.Puntaje}/5.",
                Link = $"/SupportTickets/Details/{t.Id}",
                Fecha = DateTimeOffset.UtcNow,
                Estado = NotificationState.Pendiente
            }, ct);
            await _notify.SaveChangesAsync(ct);
        }

        return true;
    }
}