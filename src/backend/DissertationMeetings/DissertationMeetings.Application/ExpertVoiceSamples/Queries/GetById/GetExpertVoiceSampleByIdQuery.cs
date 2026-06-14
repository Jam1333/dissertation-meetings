using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetById;

public record GetExpertVoiceSampleByIdQuery(Guid Id) : IQuery<Result<ExpertVoiceSampleResponse>>;
