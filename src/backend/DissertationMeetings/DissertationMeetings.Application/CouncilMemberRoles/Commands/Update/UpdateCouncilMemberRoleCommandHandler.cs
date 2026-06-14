using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Update;

internal sealed class UpdateCouncilMemberRoleCommandHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : ICommandHandler<UpdateCouncilMemberRoleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateCouncilMemberRoleCommand command, CancellationToken cancellationToken)
    {
        CouncilMemberRole? councilMemberRole = await councilMemberRoleRepository.GetByIdAsync(command.Id);

        if (councilMemberRole is null)
        {
            return CouncilMemberRoleErrors.NotFound(command.Id);
        }

        councilMemberRole.UpdateName(command.Name);

        await councilMemberRoleRepository.UpdateAsync(councilMemberRole);

        return Unit.Value;
    }
}
