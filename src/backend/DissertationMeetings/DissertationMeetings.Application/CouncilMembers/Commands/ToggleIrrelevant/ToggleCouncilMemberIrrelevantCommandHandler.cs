using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.ToggleIrrelevant;

internal sealed class ToggleCouncilMemberIrrelevantCommandHandler(
    ICouncilMemberRepository councilMemberRepository) : ICommandHandler<ToggleCouncilMemberIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleCouncilMemberIrrelevantCommand command, CancellationToken cancellationToken)
    {
        CouncilMember? councilMember = await councilMemberRepository.GetByIdAsync(command.Id);

        if (councilMember is null)
        {
            return CouncilMemberErrors.NotFound(command.Id);
        }

        councilMember.ToggleIrrelevantFlag();

        await councilMemberRepository.UpdateAsync(councilMember);

        return Unit.Value;
    }
}
