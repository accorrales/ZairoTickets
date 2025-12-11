using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.Entities.Support;

namespace Zairo.Application.Features.Support.Commands;
public sealed record MarkNotificationAsAttendedCommand(Guid NotificationId, Guid ActorUserId) : IRequest<bool>;
public sealed record MarkAllMyNotificationsAsAttendedCommand(Guid UserId) : IRequest<int>;

public sealed class MarkNotificationAsAttendedHandler : IRequestHandler<MarkNotificationAsAttendedCommand, bool>
{
    private readonly INotificationReadRepository _read;
    private readonly INotificationWriteRepository _write;

    public MarkNotificationAsAttendedHandler(INotificationReadRepository read, INotificationWriteRepository write)
    { _read = read; _write = write; }

    public async Task<bool> Handle(MarkNotificationAsAttendedCommand request, CancellationToken ct)
    {
        var n = await _read.GetByIdAsync(request.NotificationId, ct);
        if (n is null || n.UsuarioId != request.ActorUserId) return false;
        n.Estado = NotificationState.Atendida;
        await _write.SaveChangesAsync(ct);
        return true;
    }
}

public sealed class MarkAllMyNotificationsAsAttendedHandler : IRequestHandler<MarkAllMyNotificationsAsAttendedCommand, int>
{
    private readonly INotificationReadRepository _read;
    private readonly INotificationWriteRepository _write;

    public MarkAllMyNotificationsAsAttendedHandler(INotificationReadRepository read, INotificationWriteRepository write)
    { _read = read; _write = write; }

    public async Task<int> Handle(MarkAllMyNotificationsAsAttendedCommand request, CancellationToken ct)
    {
        var list = await _read.ListForUserAsync(request.UserId, onlyPending: true, ct);
        foreach (var n in list) n.Estado = NotificationState.Atendida;
        return await _write.SaveChangesAsync(ct);
    }
}
