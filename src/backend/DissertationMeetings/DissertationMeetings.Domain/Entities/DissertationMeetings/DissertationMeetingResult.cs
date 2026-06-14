using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public sealed class DissertationMeetingResult : Entity
{
    public Guid DissertationMeetingId { get; private set; }
    public DissertationMeeting DissertationMeeting { get; set; } = null!;
    public int PositiveVotes { get; private set; }
    public int NegativeVotes { get; private set; }

    private DissertationMeetingResult() { }

    private DissertationMeetingResult(
        Guid dissertationMeetingId, 
        int positiveVotes, 
        int negativeVotes)
    {
        DissertationMeetingId = dissertationMeetingId;
        PositiveVotes = positiveVotes;
        NegativeVotes = negativeVotes;
    }

    public static DissertationMeetingResult Create(
        Guid dissertationMeetingId,
        int positiveVotes,
        int negativeVotes)
    {
        return new DissertationMeetingResult(
            dissertationMeetingId,
            positiveVotes,
            negativeVotes);
    }

    public void UpdateInformation(int positiveVotes, int negativeVotes)
    {
        PositiveVotes = positiveVotes;
        NegativeVotes = negativeVotes;
    }
}
