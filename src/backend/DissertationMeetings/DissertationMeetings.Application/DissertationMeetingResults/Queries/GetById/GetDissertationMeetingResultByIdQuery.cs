using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Queries.GetById;

public record GetDissertationMeetingResultByIdQuery(Guid Id) : IQuery<Result<DissertationMeetingResultResponse>>;
