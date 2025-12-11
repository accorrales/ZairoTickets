using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Features.Tiers.Commands;

public sealed record SetTierEstadoCommand(Guid TierId, TierEstado NuevoEstado) : IRequest<bool>;

public sealed class SetTierEstadoHandler : IRequestHandler<SetTierEstadoCommand, bool>
{
    private readonly ITierReadRepository _read;
    private readonly ITierWriteRepository _write;

    public SetTierEstadoHandler(ITierReadRepository read, ITierWriteRepository write)
    { _read = read; _write = write; }

    public async Task<bool> Handle(SetTierEstadoCommand request, CancellationToken ct)
    {
        var t = await _read.GetByIdAsync(request.TierId, ct);
        if (t is null) return false;

        // Reglas:
        if (request.NuevoEstado == TierEstado.Abierto)
        {
            // no puede haber otro abierto en el mismo evento
            var existsOpen = await _read.ExistsOpenInEventoAsync(t.EventoId, t.Id, ct);
            if (existsOpen) throw new InvalidOperationException("Ya existe otro Tier abierto para este evento.");
            if (t.Vendidos >= t.Cupo) throw new InvalidOperationException("No se puede abrir un Tier agotado.");
        }

        if (request.NuevoEstado == TierEstado.Agotado && t.Vendidos < t.Cupo)
        {
            // permitir marcar agotado por decisión admin solo si está lleno
            throw new InvalidOperationException("Solo puede marcarse Agotado cuando Vendidos == Cupo.");
        }

        t.Estado = request.NuevoEstado;
        await _write.UpdateAsync(t, ct);
        await _write.SaveChangesAsync(ct);
        return true;
    }
}