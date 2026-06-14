using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Delete;

internal sealed class DeleteCouncilMemberRoleCommandHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : ICommandHandler<DeleteCouncilMemberRoleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteCouncilMemberRoleCommand command, CancellationToken cancellationToken)
    {
        CouncilMemberRole? councilMemberRole = await councilMemberRoleRepository.GetByIdAsync(command.Id);

        if (councilMemberRole is null)
        {
            return CouncilMemberRoleErrors.NotFound(command.Id);
        }

        await councilMemberRoleRepository.DeleteAsync(councilMemberRole);

        return Unit.Value;
    }
}
