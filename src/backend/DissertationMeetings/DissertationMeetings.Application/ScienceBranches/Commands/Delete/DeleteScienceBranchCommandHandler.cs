using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Delete;

internal sealed class DeleteScienceBranchCommandHandler(
    IScienceBranchRepository scienceBranchRepository) : ICommandHandler<DeleteScienceBranchCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteScienceBranchCommand command, CancellationToken cancellationToken)
    {
        ScienceBranch? scienceBranch = await scienceBranchRepository.GetByIdAsync(command.Id);

        if (scienceBranch is null)
        {
            return ScienceBranchErrors.NotFound(command.Id);
        }

        await scienceBranchRepository.DeleteAsync(scienceBranch);

        return Unit.Value;
    }
}
