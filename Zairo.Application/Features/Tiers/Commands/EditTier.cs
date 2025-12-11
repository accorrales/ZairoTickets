using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.DTOs.Events;
using Zairo.Application.Entities.Events;

namespace Zairo.Application.Features.Tiers.Commands;

public sealed record EditTierCommand(TierFormDto Data) : IRequest<bool>;

public sealed class EditTierHandler : IRequestHandler<EditTierCommand, bool>
{
    private readonly ITierReadRepository _read;
    private readonly ITierWriteRepository _write;

    public EditTierHandler(ITierReadRepository read, ITierWriteRepository write)
    {
        _read = read; _write = write;
    }

    public async Task<bool> Handle(EditTierCommand request, CancellationToken ct)
    {
        var d = request.Data;
        if (d.Id is null) return false;

        var t = await _read.GetByIdAsync(d.Id.Value, ct);
        if (t is null) return false;

        // Regla: no bajar cupo por debajo de vendidos
        if (d.Cupo < t.Vendidos)
            throw new InvalidOperationException("No se puede reducir el cupo por debajo de los tickets ya vendidos.");

        // Si quieren abrir este Tier (y antes no estaba abierto), validar exclusividad
        if (d.Estado == TierEstado.Abierto)
        {
            var existsOpen = await _read.ExistsOpenInEventoAsync(t.EventoId, t.Id, ct);
            if (existsOpen) throw new InvalidOperationException("Ya existe otro Tier abierto para este evento.");
        }

        // Convertir DateTime? local a UTC
        static DateTimeOffset? ToUtc(DateTime? local) =>
            local.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(local.Value, DateTimeKind.Local)).ToUniversalTime()
                : null;

        t.Nombre = d.Nombre;
        t.Precio = d.Precio;
        t.Cupo = d.Cupo;
        // t.Vendidos: por ahora NO se edita desde el form para evitar inconsistencias (se mueve por ventas reales)
        t.Estado = d.Estado;
        t.Orden = d.Orden;
        t.Abre = ToUtc(d.AbreLocal);
        t.Cierra = ToUtc(d.CierraLocal);

        // Regla automática: si vendidos == cupo ⇒ Agotado
        if (t.Vendidos == t.Cupo)
            t.Estado = TierEstado.Agotado;

        await _write.UpdateAsync(t, ct);
        await _write.SaveChangesAsync(ct);
        return true;
    }
}
