using Microsoft.EntityFrameworkCore;
using TeamPulse.Application.Abstractions;
using TeamPulse.Domain;

namespace TeamPulse.Infrastructure.Repositories;

public sealed class InMemoryPulseRepository(PulseDbContext db) : IPulseRepository
{
    public async Task AddPulseAsync(PulseEntry entry, CancellationToken ct)
    {
        db.PulseEntries.Add(entry);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<PulseEntry>> ListPulsesAsync(CancellationToken ct)
    {
        return await db.PulseEntries.AsNoTracking().ToListAsync(ct);
    }
}
