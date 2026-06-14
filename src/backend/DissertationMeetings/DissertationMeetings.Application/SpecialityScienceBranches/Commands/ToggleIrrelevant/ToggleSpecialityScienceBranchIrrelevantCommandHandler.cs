using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.ToggleIrrelevant;

internal sealed class ToggleSpecialityScienceBranchIrrelevantCommandHandler(
    ISpecialityScienceBranchRepository specialityScienceBranchRepository) : ICommandHandler<ToggleSpecialityScienceBranchIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleSpecialityScienceBranchIrrelevantCommand command, CancellationToken cancellationToken)
    {
        SpecialityScienceBranch? specialityScienceBranch = await specialityScienceBranchRepository.GetByIdAsync(command.Id);

        if (specialityScienceBranch is null)
        {
            return SpecialityScienceBranchErrors.NotFound(command.Id);
        }

        specialityScienceBranch.ToggleIrrelevantFlag();
        await specialityScienceBranchRepository.UpdateAsync(specialityScienceBranch);

        return Unit.Value;
    }
}
