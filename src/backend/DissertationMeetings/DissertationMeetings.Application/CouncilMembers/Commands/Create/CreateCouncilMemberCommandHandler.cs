using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.Create;

internal sealed class CreateCouncilMemberCommandHandler(
    ICouncilMemberRepository councilMemberRepository,
    IExpertRepository expertRepository,
    ICouncilRepository councilRepository,
    ICouncilMemberRoleRepository councilMemberRoleRepository) : ICommandHandler<CreateCouncilMemberCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCouncilMemberCommand command, CancellationToken cancellationToken)
    {
        bool expertExists = await expertRepository.ExistsByIdAsync(command.ExpertId);

        if (!expertExists)
        {
            return ExpertErrors.NotFound(command.ExpertId);
        }

        bool councilExists = await councilRepository.ExistsByIdAsync(command.CouncilId);

        if (!councilExists)
        {
            return CouncilErrors.NotFound(command.CouncilId);
        }

        bool councilMemberRoleExists = await councilMemberRoleRepository.ExistsByIdAsync(command.CouncilMemberRoleId);

        if (!councilMemberRoleExists)
        {
            return CouncilMemberRoleErrors.NotFound(command.CouncilMemberRoleId);
        }

        var councilMember = CouncilMember.Create(
            command.ExpertId,
            command.CouncilId,
            command.CouncilMemberRoleId);

        await councilMemberRepository.CreateAsync(councilMember);

        return councilMember.Id;
    }
}
