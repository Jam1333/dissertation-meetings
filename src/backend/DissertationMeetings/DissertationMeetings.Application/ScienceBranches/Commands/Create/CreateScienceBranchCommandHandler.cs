using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Create;

internal sealed class CreateScienceBranchCommandHandler(
    IScienceBranchRepository scienceBranchRepository) : ICommandHandler<CreateScienceBranchCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateScienceBranchCommand command, CancellationToken cancellationToken)
    {
        var scienceBranch = ScienceBranch.Create(command.Name);

        await scienceBranchRepository.CreateAsync(scienceBranch);

        return scienceBranch.Id;
    }
}
