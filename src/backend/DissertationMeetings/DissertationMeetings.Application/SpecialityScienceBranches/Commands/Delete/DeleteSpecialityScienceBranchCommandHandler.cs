using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.Delete;

internal sealed class DeleteSpecialityScienceBranchCommandHandler(
    ISpecialityScienceBranchRepository specialityScienceBranchRepository) : ICommandHandler<DeleteSpecialityScienceBranchCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteSpecialityScienceBranchCommand command, CancellationToken cancellationToken)
    {
        SpecialityScienceBranch? specialityScienceBranch = await specialityScienceBranchRepository.GetByIdAsync(command.Id);

        if (specialityScienceBranch is null)
        {
            return SpecialityScienceBranchErrors.NotFound(command.Id);
        }

        await specialityScienceBranchRepository.DeleteAsync(specialityScienceBranch);

        return Unit.Value;
    }
}
