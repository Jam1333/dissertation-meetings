using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.ToggleIrrelevant;

internal sealed class ToggleExpertIrrelevantCommandHandler(
    IExpertRepository expertRepository) : ICommandHandler<ToggleExpertIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleExpertIrrelevantCommand command, CancellationToken cancellationToken)
    {
        Expert? expert = await expertRepository.GetByIdAsync(command.Id);

        if (expert is null)
        {
            return ExpertErrors.NotFound(command.Id);
        }

        expert.ToggleIrrelevantFlag();

        await expertRepository.UpdateAsync(expert);

        return Unit.Value;
    }
}
