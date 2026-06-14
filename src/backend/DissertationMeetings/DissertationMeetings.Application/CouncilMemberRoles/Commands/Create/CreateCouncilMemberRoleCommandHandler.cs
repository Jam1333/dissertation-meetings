using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Create;

internal sealed class CreateCouncilMemberRoleCommandHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : ICommandHandler<CreateCouncilMemberRoleCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCouncilMemberRoleCommand command, CancellationToken cancellationToken)
    {
        var councilMemberRole = CouncilMemberRole.Create(command.Name);

        await councilMemberRoleRepository.CreateAsync(councilMemberRole);

        return councilMemberRole.Id;
    }
}
