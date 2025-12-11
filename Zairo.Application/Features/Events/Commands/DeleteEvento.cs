using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;

namespace Zairo.Application.Features.Events.Commands;

public sealed record DeleteEventoCommand(Guid Id) : IRequest<bool>;

public sealed class DeleteEventoHandler : IRequestHandler<DeleteEventoCommand, bool>
{
    private readonly IEventoReadRepository _read;
    private readonly IEventoWriteRepository _write;

    public DeleteEventoHandler(IEventoReadRepository read, IEventoWriteRepository write)
    {
        _read = read;
        _write = write;
    }

    public async Task<bool> Handle(DeleteEventoCommand request, CancellationToken ct)
    {
        var e = await _read.GetByIdAsync(request.Id, ct);
        if (e is null) return false;

        await _write.DeleteAsync(e, ct);
        await _write.SaveChangesAsync(ct);
        return true;
    }
}
