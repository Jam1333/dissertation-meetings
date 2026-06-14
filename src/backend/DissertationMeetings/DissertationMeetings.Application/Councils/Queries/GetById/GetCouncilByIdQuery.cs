using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetById;

public record GetCouncilByIdQuery(
    Guid Id, 
    bool IncludeMembers, 
    bool IncludeSpecialities) : IQuery<Result<CouncilResponse>>;
