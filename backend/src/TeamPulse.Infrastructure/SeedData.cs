using TeamPulse.Domain;

namespace TeamPulse.Infrastructure;

public static class SeedData
{
    public static readonly PulseCategory[] Categories =
    [
        new PulseCategory(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Workload"),
        new PulseCategory(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Collaboration"),
        new PulseCategory(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Wellbeing"),
        new PulseCategory(Guid.Parse("44444444-4444-4444-4444-444444444444"), "Team Dynamics"),
        new PulseCategory(Guid.Parse("55555555-5555-5555-5555-555555555555"), "Environment"),
    ];
}
