using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Render;

public record RenderTranscriptJobCommand(
    Guid DissertationMeetingId,
    IEnumerable<TranscriptJobSegment> TranscriptJobSegments,
    bool isDebug) : ICommand<Result<FileResponse>>;
