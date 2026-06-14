using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetTranscriptFileById;

public record GetTranscriptJobTranscriptFileQuery(
    Guid Id,
    bool IsDebug) : IQuery<Result<FileResponse>>;
