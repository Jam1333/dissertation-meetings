namespace DissertationMeetings.Application.Abstractions.AI;

public interface ISpeakerAssigner
{
    Task<IReadOnlyList<Segment>> AssignSpeakers(
        IEnumerable<Segment> segments,
        IEnumerable<Speaker> speakers);
}
