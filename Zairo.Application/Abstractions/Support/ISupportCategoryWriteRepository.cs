using Zairo.Application.Entities.Support;

namespace Zairo.Application.Abstractions.Support;

public interface ISupportCategoryWriteRepository
{
    Task AddAsync(SupportCategory category, CancellationToken ct = default);
    Task UpdateAsync(SupportCategory category, CancellationToken ct = default);
    Task DeleteAsync(SupportCategory category, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

