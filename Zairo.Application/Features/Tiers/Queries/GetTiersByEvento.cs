using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Features.Tiers.Queries;

public sealed record GetTiersByEventoQuery(Guid EventoId) : IRequest<List<TierListDto>>;

public sealed class GetTiersByEventoHandler : IRequestHandler<GetTiersByEventoQuery, List<TierListDto>>
{
    private readonly ITierReadRepository _repo;
    public GetTiersByEventoHandler(ITierReadRepository repo) => _repo = repo;

    public async Task<List<TierListDto>> Handle(GetTiersByEventoQuery request, CancellationToken ct)
    {
        var tiers = await _repo.GetByEventoAsync(request.EventoId, ct);

        return tiers
            .OrderBy(t => t.Orden)
            .Select(t => new TierListDto(
                t.Id,
                t.EventoId,
                t.Nombre,
                t.Precio,
                t.Cupo,
                t.Vendidos,
                t.Estado,
                t.Orden,
                t.Abre,   // DateTimeOffset? (UTC en BD)
                t.Cierra  // DateTimeOffset? (UTC en BD)
            ))
            .ToList();
    }
}
