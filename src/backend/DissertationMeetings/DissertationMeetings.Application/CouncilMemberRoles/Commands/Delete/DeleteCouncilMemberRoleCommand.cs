using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Delete;

public record DeleteCouncilMemberRoleCommand(Guid Id) : ICommand<Result<Unit>>;
