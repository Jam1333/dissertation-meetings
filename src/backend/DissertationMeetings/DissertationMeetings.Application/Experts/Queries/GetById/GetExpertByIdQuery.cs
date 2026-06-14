using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Queries.GetById;

public record GetExpertByIdQuery(
    Guid Id, 
    bool IncludeVoiceSample) : IQuery<Result<ExpertResponse>>;
