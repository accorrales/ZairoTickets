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

public sealed record CreateTierCommand(TierFormDto Data) : IRequest<Guid>;

public sealed class CreateTierHandler : IRequestHandler<CreateTierCommand, Guid>
{
    private readonly ITierReadRepository _read;
    private readonly ITierWriteRepository _write;

    public CreateTierHandler(ITierReadRepository read, ITierWriteRepository write)
    {
        _read = read; _write = write;
    }

    public async Task<Guid> Handle(CreateTierCommand request, CancellationToken ct)
    {
        var d = request.Data;

        // Regla: si viene "Abierto", no puede haber otro abierto en el evento
        if (d.Estado == TierEstado.Abierto)
        {
            var existsOpen = await _read.ExistsOpenInEventoAsync(d.EventoId, null, ct);
            if (existsOpen) throw new InvalidOperationException("Ya existe un Tier abierto para este evento.");
        }

        // Convertir DateTime? local a UTC (DateTimeOffset?) para BD
        static DateTimeOffset? ToUtc(DateTime? local) =>
            local.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(local.Value, DateTimeKind.Local)).ToUniversalTime()
                : null;

        var entity = new TicketTier
        {
            Id = Guid.NewGuid(),
            EventoId = d.EventoId,
            Nombre = d.Nombre,
            Precio = d.Precio,
            Cupo = d.Cupo,
            Vendidos = Math.Max(0, d.Vendidos), // por si el form trae 0/omiso
            Estado = d.Estado,
            Orden = d.Orden,
            Abre = ToUtc(d.AbreLocal),
            Cierra = ToUtc(d.CierraLocal)
        };

        // Regla: vendidos ≤ cupo
        if (entity.Vendidos > entity.Cupo)
            throw new InvalidOperationException("Los vendidos no pueden ser mayores al cupo.");

        // Regla: si está vendido el total, forzar Agotado
        if (entity.Vendidos == entity.Cupo)
            entity.Estado = TierEstado.Agotado;

        await _write.AddAsync(entity, ct);
        await _write.SaveChangesAsync(ct);
        return entity.Id;
    }
}
