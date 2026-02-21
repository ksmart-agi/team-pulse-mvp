using FluentValidation;
using MediatR;
using TeamPulse.Application.Abstractions;
using TeamPulse.Domain;

namespace TeamPulse.Application.Pulse;

public static class SubmitPulse
{
    public sealed record Command(int Score, string? Comment, Guid CategoryId) : IRequest;

    public sealed class Validator : AbstractValidator<Command>
    {
        public const int MaxCommentLength = 500;

        public Validator()
        {
            RuleFor(x => x.Score).InclusiveBetween(1, 5);
            RuleFor(x => x.CategoryId).NotEmpty();
            RuleFor(x => x.Comment).MaximumLength(MaxCommentLength);
        }
    }

    public sealed class Handler(ICategoryRepository categories, IPulseRepository pulses) : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken ct)
        {
            if (!await categories.ExistsAsync(request.CategoryId, ct))
                throw new ArgumentException("categoryId must exist");

            var entry = new PulseEntry(
                id: Guid.NewGuid(),
                score: request.Score,
                comment: request.Comment,
                categoryId: request.CategoryId,
                createdAt: DateTimeOffset.UtcNow
            );

            await pulses.AddPulseAsync(entry, ct);
        }
    }
}
