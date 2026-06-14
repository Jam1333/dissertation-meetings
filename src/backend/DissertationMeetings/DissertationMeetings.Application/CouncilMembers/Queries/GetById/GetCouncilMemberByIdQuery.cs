using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Queries.GetById;

public record GetCouncilMemberByIdQuery(Guid Id) : IQuery<Result<CouncilMemberResponse>>;
