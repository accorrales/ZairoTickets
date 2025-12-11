using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Support;
using Zairo.Application.DTOs.Support;

namespace Zairo.Application.Features.Support.Queries;

public sealed record GetTicketDetailsQuery(Guid TicketId) : IRequest<SupportTicketDetailsDto?>;

public sealed class GetTicketDetailsHandler : IRequestHandler<GetTicketDetailsQuery, SupportTicketDetailsDto?>
{
    private readonly ITicketReadRepository _read;
    public GetTicketDetailsHandler(ITicketReadRepository read) => _read = read;

    public async Task<SupportTicketDetailsDto?> Handle(GetTicketDetailsQuery request, CancellationToken ct)
    {
        var t = await _read.GetByIdAsync(request.TicketId, ct);
        if (t is null) return null;

        var hist = t.Historial
            .OrderBy(h => h.Fecha)
            .Select(h => new SupportTicketDetailsDto.HistoryItem(
                h.Fecha,
                h.UsuarioId,
                h.Estado,
                h.Observacion,
                h.Adjuntos.Select(a => a.Url).ToList()
            ))
            .ToList();

        return new SupportTicketDetailsDto(
            t.Id,
            t.Titulo,
            t.Descripcion,
            t.Categoria.Nombre,
            t.Prioridad,
            t.Estado,
            t.FechaCreacion,
            t.SlaRespuestaDeadline,
            t.SlaResolucionDeadline,
            t.CumplioSlaRespuesta,
            t.CumplioSlaResolucion,
            t.FechaCierre,
            hist
        );
    }
}
