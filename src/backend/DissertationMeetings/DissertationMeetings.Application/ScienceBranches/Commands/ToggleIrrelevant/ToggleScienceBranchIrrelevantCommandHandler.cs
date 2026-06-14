using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.ToggleIrrelevant;

internal sealed class ToggleScienceBranchIrrelevantCommandHandler(
    IScienceBranchRepository scienceBranchRepository) : ICommandHandler<ToggleScienceBranchIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleScienceBranchIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ScienceBranch? scienceBranch = await scienceBranchRepository.GetByIdAsync(command.Id);

        if (scienceBranch is null)
        {
            return ScienceBranchErrors.NotFound(command.Id);
        }

        scienceBranch.ToggleIrrelevantFlag();
        await scienceBranchRepository.UpdateAsync(scienceBranch);

        return Unit.Value;
    }
}
