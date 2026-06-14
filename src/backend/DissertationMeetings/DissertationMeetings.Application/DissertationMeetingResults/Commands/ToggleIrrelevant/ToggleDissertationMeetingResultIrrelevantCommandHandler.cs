using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.ToggleIrrelevant;

internal sealed class ToggleDissertationMeetingResultIrrelevantCommandHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository) : ICommandHandler<ToggleDissertationMeetingResultIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleDissertationMeetingResultIrrelevantCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingResult? dissertationMeetingResult = await dissertationMeetingResultRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingResult is null)
        {
            return DissertationMeetingResultErrors.NotFound(command.Id);
        }

        dissertationMeetingResult.ToggleIrrelevantFlag();

        await dissertationMeetingResultRepository.UpdateAsync(dissertationMeetingResult);

        return Unit.Value;
    }
}
