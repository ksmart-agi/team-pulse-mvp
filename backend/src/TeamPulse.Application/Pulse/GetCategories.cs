using MediatR;
using TeamPulse.Application.Abstractions;

namespace TeamPulse.Application.Pulse;

public static class GetCategories
{
    public sealed record Query : IRequest<Response>;
    public sealed record CategoryDto(Guid Id, string Name);
    public sealed record Response(IReadOnlyList<CategoryDto> Categories);

    public sealed class Handler(ICategoryRepository categories) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken ct)
        {
            var cats = await categories.ListAsync(ct);
            return new Response(cats.Select(c => new CategoryDto(c.Id, c.Name)).ToList());
        }
    }
}
