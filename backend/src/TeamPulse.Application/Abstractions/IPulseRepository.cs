using TeamPulse.Domain;

namespace TeamPulse.Application.Abstractions;

public interface IPulseRepository
{
    Task AddPulseAsync(PulseEntry entry, CancellationToken ct);
    Task<IReadOnlyList<PulseEntry>> ListPulsesAsync(CancellationToken ct);
}
