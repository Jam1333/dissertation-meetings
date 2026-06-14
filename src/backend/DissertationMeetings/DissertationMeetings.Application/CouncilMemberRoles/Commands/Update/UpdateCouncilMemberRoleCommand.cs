using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Update;

public record UpdateCouncilMemberRoleCommand(
    Guid Id, 
    string Name) : ICommand<Result<Unit>>;
