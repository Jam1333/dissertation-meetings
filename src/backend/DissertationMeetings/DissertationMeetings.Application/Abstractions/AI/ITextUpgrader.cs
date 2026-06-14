namespace DissertationMeetings.Application.Abstractions.AI;

public interface ITextUpgrader
{
    Task<IReadOnlyList<Segment>> UpgradeTextAsync(
        IEnumerable<Segment> segments,
        IEnumerable<Speaker> speakers,
        int batchSize = 500);
}
