using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;

namespace Zairo.Application.Features.Support.Queries;

public sealed record ListClientTicketsQuery(Guid ClienteId) : IRequest<List<SupportTicketListDto>>;

public sealed class ListClientTicketsHandler : IRequestHandler<ListClientTicketsQuery, List<SupportTicketListDto>>
{
    private readonly ITicketReadRepository _read;

    public ListClientTicketsHandler(ITicketReadRepository read) => _read = read;

    public async Task<List<SupportTicketListDto>> Handle(ListClientTicketsQuery request, CancellationToken ct)
    {
        var list = await _read.ListForClientAsync(request.ClienteId, ct);

        return list.Select(t =>
        {
            var remaining = t.SlaResolucionDeadline - DateTimeOffset.UtcNow;
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
            string fmt = (remaining.Days > 0 ? $"{remaining.Days}d " : "")
                       + $"{remaining.Hours:00}:{remaining.Minutes:00}";

            return new SupportTicketListDto(
                t.Id,
                t.Titulo,
                t.Categoria.Nombre,
                t.Prioridad,
                t.Estado,
                t.FechaCreacion,
                t.SlaResolucionDeadline,
                fmt
            );
        }).ToList();
    }
}
