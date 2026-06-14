using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetById;

public record GetTranscriptJobByIdQuery(Guid Id) : IQuery<Result<TranscriptJobResponse>>;
