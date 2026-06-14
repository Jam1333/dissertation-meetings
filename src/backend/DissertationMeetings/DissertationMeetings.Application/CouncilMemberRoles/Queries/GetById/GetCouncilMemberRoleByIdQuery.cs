using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Queries.GetById;

public record GetCouncilMemberRoleByIdQuery(Guid Id) : IQuery<Result<CouncilMemberRoleResponse>>;
