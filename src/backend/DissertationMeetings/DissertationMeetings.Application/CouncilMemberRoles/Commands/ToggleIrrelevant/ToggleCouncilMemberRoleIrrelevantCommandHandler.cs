using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.ToggleIrrelevant;

internal sealed class ToggleCouncilMemberRoleIrrelevantCommandHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : ICommandHandler<ToggleCouncilMemberRoleIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleCouncilMemberRoleIrrelevantCommand command, CancellationToken cancellationToken)
    {
        CouncilMemberRole? councilMemberRole = await councilMemberRoleRepository.GetByIdAsync(command.Id);

        if (councilMemberRole is null)
        {
            return CouncilMemberRoleErrors.NotFound(command.Id);
        }

        councilMemberRole.ToggleIrrelevantFlag();

        await councilMemberRoleRepository.UpdateAsync(councilMemberRole);

        return Unit.Value;
    }
}
