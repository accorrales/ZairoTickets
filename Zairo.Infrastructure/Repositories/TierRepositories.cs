using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zairo.Application.Abstractions.Repositories;
using Zairo.Application.Entities.Events;
using Zairo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Zairo.Infrastructure.Repositories;

public sealed class TierReadRepository : ITierReadRepository
{
    private readonly ZairoDbContext _db;
    public TierReadRepository(ZairoDbContext db) => _db = db;

    public Task<List<TicketTier>> GetByEventoAsync(Guid eventoId, CancellationToken ct = default) =>
        _db.TicketTiers
           .AsNoTracking()
           .Where(t => t.EventoId == eventoId)
           .OrderBy(t => t.Orden)
           .ToListAsync(ct);

    public Task<TicketTier?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.TicketTiers.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> ExistsOpenInEventoAsync(Guid eventoId, Guid? exceptTierId = null, CancellationToken ct = default) =>
        _db.TicketTiers
           .AsNoTracking()
           .AnyAsync(t =>
               t.EventoId == eventoId &&
               t.Estado == TierEstado.Abierto &&
               (exceptTierId == null || t.Id != exceptTierId.Value),
               ct);
}

public sealed class TierWriteRepository : ITierWriteRepository
{
    private readonly ZairoDbContext _db;
    public TierWriteRepository(ZairoDbContext db) => _db = db;

    public async Task AddAsync(TicketTier tier, CancellationToken ct = default)
        => await _db.TicketTiers.AddAsync(tier, ct);

    public Task UpdateAsync(TicketTier tier, CancellationToken ct = default)
    {
        _db.TicketTiers.Update(tier);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(TicketTier tier, CancellationToken ct = default)
    {
        _db.TicketTiers.Remove(tier);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
