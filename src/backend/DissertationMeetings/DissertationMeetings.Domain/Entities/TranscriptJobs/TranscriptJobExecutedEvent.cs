using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.TranscriptJobs;

public record TranscriptJobExecutedEvent(Guid TranscriptJobId) : IEvent;
