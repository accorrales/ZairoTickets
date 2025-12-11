using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;

namespace Zairo.Application.Features.Tiers.Commands;

public sealed record DeleteTierCommand(Guid TierId) : IRequest<bool>;

public sealed class DeleteTierHandler : IRequestHandler<DeleteTierCommand, bool>
{
    private readonly ITierReadRepository _read;
    private readonly ITierWriteRepository _write;

    public DeleteTierHandler(ITierReadRepository read, ITierWriteRepository write)
    {
        _read = read; _write = write;
    }

    public async Task<bool> Handle(DeleteTierCommand request, CancellationToken ct)
    {
        var t = await _read.GetByIdAsync(request.TierId, ct);
        if (t is null) return false;

        // Regla: no eliminar si tiene ventas
        if (t.Vendidos > 0)
            throw new InvalidOperationException("No se puede eliminar un Tier que ya tiene tickets vendidos.");

        await _write.DeleteAsync(t, ct);
        await _write.SaveChangesAsync(ct);
        return true;
    }
}
