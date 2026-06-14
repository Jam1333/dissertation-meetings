using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;

namespace DissertationMeetings.Application.Abstractions.Transcripts;

public record TranscriptData(
    IEnumerable<TranscriptSegment> TranscriptSegments,
    DissertationMeetingResponse DissertationMeeting);
