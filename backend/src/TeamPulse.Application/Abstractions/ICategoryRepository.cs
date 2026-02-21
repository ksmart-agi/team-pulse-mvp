using TeamPulse.Domain;

namespace TeamPulse.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<PulseCategory>> ListAsync(CancellationToken ct);
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken ct);
}
