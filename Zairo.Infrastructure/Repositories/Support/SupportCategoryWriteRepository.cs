using Zairo.Application.Abstractions.Support;
using Zairo.Application.Entities.Support;
using Zairo.Infrastructure.Persistence;

namespace Zairo.Infrastructure.Persistence.Repositories.Support;

public sealed class SupportCategoryWriteRepository : ISupportCategoryWriteRepository
{
    private readonly ZairoDbContext _db;
    public SupportCategoryWriteRepository(ZairoDbContext db) => _db = db;

    public Task AddAsync(SupportCategory category, CancellationToken ct = default)
    {
        _db.SupportCategories.Add(category);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(SupportCategory category, CancellationToken ct = default)
    {
        _db.SupportCategories.Update(category);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(SupportCategory category, CancellationToken ct = default)
    {
        _db.SupportCategories.Remove(category);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
