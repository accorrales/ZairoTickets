using MediatR;
using Microsoft.EntityFrameworkCore;
using Zairo.Application.Abstractions.Common;
using Zairo.Application.Abstractions.Support;

public sealed record DeleteSupportCategoryCommand(Guid Id) : IRequest;

public sealed class DeleteSupportCategoryHandler
    : IRequestHandler<DeleteSupportCategoryCommand>
{
    private readonly IQueryDb _db;
    private readonly ISupportCategoryWriteRepository _write;

    public DeleteSupportCategoryHandler(IQueryDb db, ISupportCategoryWriteRepository write)
    {
        _db = db; _write = write;
    }

    public async Task Handle(DeleteSupportCategoryCommand request, CancellationToken ct)
    {
        var c = await _db.SupportCategories
                         .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (c is null) return;

        var tieneTickets = await _db.SupportTickets
                                    .AnyAsync(t => t.CategoriaId == c.Id, ct);
        if (tieneTickets)
            throw new InvalidOperationException("No puede eliminarse: tiene tickets asociados.");

        await _write.DeleteAsync(c, ct);
        await _write.SaveChangesAsync(ct);
        // sin return
    }
}


