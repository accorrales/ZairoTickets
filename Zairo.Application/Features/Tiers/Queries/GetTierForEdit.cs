using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;

namespace Zairo.Application.Features.Tiers.Queries;

public sealed record GetTierForEditQuery(Guid TierId) : IRequest<TierFormDto?>;

public sealed class GetTierForEditHandler : IRequestHandler<GetTierForEditQuery, TierFormDto?>
{
    private readonly ITierReadRepository _repo;
    public GetTierForEditHandler(ITierReadRepository repo) => _repo = repo;

    public async Task<TierFormDto?> Handle(GetTierForEditQuery request, CancellationToken ct)
    {
        var t = await _repo.GetByIdAsync(request.TierId, ct);
        if (t is null) return null;

        return new TierFormDto
        {
            Id = t.Id,
            EventoId = t.EventoId,
            Nombre = t.Nombre,
            Precio = t.Precio,
            Cupo = t.Cupo,
            Vendidos = t.Vendidos,
            Estado = t.Estado,
            Orden = t.Orden,
            // Convertimos de UTC (en BD) a hora local para <input type="datetime-local">
            AbreLocal = t.Abre?.ToLocalTime().DateTime,
            CierraLocal = t.Cierra?.ToLocalTime().DateTime
        };
    }
}
