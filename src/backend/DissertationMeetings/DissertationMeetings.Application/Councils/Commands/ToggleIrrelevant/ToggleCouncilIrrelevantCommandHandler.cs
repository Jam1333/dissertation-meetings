using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.ToggleIrrelevant;

internal sealed class ToggleCouncilIrrelevantCommandHandler(
    ICouncilRepository councilRespository) : ICommandHandler<ToggleCouncilIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleCouncilIrrelevantCommand command, CancellationToken cancellationToken)
    {
        Council? council = await councilRespository.GetByIdAsync(command.Id);

        if (council is null)
        {
            return CouncilErrors.NotFound(command.Id);
        }

        council.ToggleIrrelevantFlag();

        await councilRespository.UpdateAsync(council);

        return Unit.Value;
    }
}
