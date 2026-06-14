using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetAudioFileById;

public record GetTranscriptJobAudioFileQuery(Guid Id) : IQuery<Result<FileResponse>>;
