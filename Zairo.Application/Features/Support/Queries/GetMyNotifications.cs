using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;

namespace Zairo.Application.Features.Support.Queries;

public sealed record GetMyNotificationsQuery(Guid UserId, bool OnlyPending)
    : IRequest<List<NotificationDto>>;

public sealed class GetMyNotificationsHandler
    : IRequestHandler<GetMyNotificationsQuery, List<NotificationDto>>
{
    private readonly INotificationReadRepository _read;

    public GetMyNotificationsHandler(INotificationReadRepository read) => _read = read;

    public async Task<List<NotificationDto>> Handle(
        GetMyNotificationsQuery request,
        CancellationToken ct)
    {
        // ✅ Opción 1: sin named argument
        var list = await _read.ListForUserAsync(request.UserId, request.OnlyPending, ct);

        // ✅ Opción 2: con named argument (si quieres)
        // var list = await _read.ListForUserAsync(request.UserId, onlyPending: request.OnlyPending, ct);

        return list
            .Select(n => new NotificationDto(n.Id, n.Tipo, n.Mensaje, n.Link, n.Fecha, n.Estado))
            .ToList();
    }
}