using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Queries.GetById;

public record GetMeetingMemberRoleByIdQuery(Guid Id) : IQuery<Result<MeetingMemberRoleResponse>>;
