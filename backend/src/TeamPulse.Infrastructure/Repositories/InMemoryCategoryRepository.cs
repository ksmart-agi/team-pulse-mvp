using Microsoft.EntityFrameworkCore;
using TeamPulse.Application.Abstractions;
using TeamPulse.Domain;

namespace TeamPulse.Infrastructure.Repositories;

public sealed class InMemoryCategoryRepository(PulseDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<PulseCategory>> ListAsync(CancellationToken ct)
        => await db.PulseCategories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<bool> ExistsAsync(Guid categoryId, CancellationToken ct)
        => await db.PulseCategories.AsNoTracking().AnyAsync(c => c.Id == categoryId, ct);
}
