using MediatR;
using TeamPulse.Application.Abstractions;

namespace TeamPulse.Application.Pulse;

public static class GetSummary
{
    public sealed record Query : IRequest<Response>;

    public sealed record CategorySummaryDto(Guid Id, string Name, int Count);

    public sealed record Response(
        int Count,
        decimal AverageScore,
        IReadOnlyDictionary<int, int> Scores,
        IReadOnlyList<CategorySummaryDto> Categories
    );

    public sealed class Handler(IPulseRepository pulses, ICategoryRepository categories) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken ct)
        {
            var entries = await pulses.ListPulsesAsync(ct);
            var cats = await categories.ListAsync(ct);

            var count = entries.Count;
            var avg = count == 0 ? 0m : Math.Round(entries.Average(e => e.Score), 2);

            var scores = Enumerable.Range(1, 5)
                .ToDictionary(s => s, s => entries.Count(e => e.Score == s));

            var catCounts = entries
                .GroupBy(e => e.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var catSummaries = cats
                .Select(c => new CategorySummaryDto(c.Id, c.Name, catCounts.GetValueOrDefault(c.Id, 0)))
                .ToList();

            return new Response(count, avg, scores, catSummaries);
        }
    }
}
