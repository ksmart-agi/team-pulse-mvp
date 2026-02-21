namespace TeamPulse.Domain;

public sealed class PulseEntry
{
    public Guid Id { get; private set; }
    public int Score { get; private set; }
    public string? Comment { get; private set; }
    public Guid CategoryId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private PulseEntry() { }

    public PulseEntry(Guid id, int score, string? comment, Guid categoryId, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("Entry id cannot be empty", nameof(id));
        if (categoryId == Guid.Empty) throw new ArgumentException("Category id cannot be empty", nameof(categoryId));
        if (score is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(score), "Score must be 1..5");

        Id = id;
        Score = score;
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment;
        CategoryId = categoryId;
        CreatedAt = createdAt;
    }
}
