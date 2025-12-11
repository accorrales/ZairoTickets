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

public sealed class EventoReadRepository : IEventoReadRepository
{
    private readonly ZairoDbContext _db;
    public EventoReadRepository(ZairoDbContext db) => _db = db;

    public Task<List<Evento>> GetAllAsync(CancellationToken ct = default) =>
        _db.Eventos.AsNoTracking().ToListAsync(ct);

    public Task<Evento?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Eventos.FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default) =>
        _db.Eventos.AnyAsync(e => e.Slug == slug && (exceptId == null || e.Id != exceptId), ct);
}

public sealed class EventoWriteRepository : IEventoWriteRepository
{
    private readonly ZairoDbContext _db;
    public EventoWriteRepository(ZairoDbContext db) => _db = db;

    public async Task AddAsync(Evento entity, CancellationToken ct = default)
        => await _db.Eventos.AddAsync(entity, ct);

    public Task UpdateAsync(Evento entity, CancellationToken ct = default)
    {
        _db.Eventos.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Evento entity, CancellationToken ct = default)
    {
        _db.Eventos.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
