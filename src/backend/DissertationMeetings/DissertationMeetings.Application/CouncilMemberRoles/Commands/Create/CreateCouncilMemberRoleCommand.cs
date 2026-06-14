using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Create;

public record CreateCouncilMemberRoleCommand(string Name) : ICommand<Result<Guid>>;
