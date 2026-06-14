using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.Create;

public record CreateCouncilMemberCommand(
    Guid ExpertId, 
    Guid CouncilId, 
    Guid CouncilMemberRoleId) : ICommand<Result<Guid>>;
