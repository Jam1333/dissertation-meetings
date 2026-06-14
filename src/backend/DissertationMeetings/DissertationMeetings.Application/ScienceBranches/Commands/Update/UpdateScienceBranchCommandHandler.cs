using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Update;

internal sealed class UpdateScienceBranchCommandHandler(
    IScienceBranchRepository scienceBranchRepository) : ICommandHandler<UpdateScienceBranchCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateScienceBranchCommand command, CancellationToken cancellationToken)
    {
        ScienceBranch? scienceBranch = await scienceBranchRepository.GetByIdAsync(command.Id);

        if (scienceBranch is null)
        {
            return ScienceBranchErrors.NotFound(command.Id);
        }

        scienceBranch.UpdateName(command.Name);

        await scienceBranchRepository.UpdateAsync(scienceBranch);

        return Unit.Value;
    }
}
