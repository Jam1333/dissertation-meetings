using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.ToggleIrrelevant;

internal sealed class ToggleDissertationMeetingIrrelevantCommandHandler(
    IDissertationMeetingRepository dissertationMeetingRepository) : ICommandHandler<ToggleDissertationMeetingIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleDissertationMeetingIrrelevantCommand command, CancellationToken cancellationToken)
    {
        DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(command.Id);

        if (dissertationMeeting is null)
        {
            return DissertationMeetingErrors.NotFound(command.Id);
        }

        dissertationMeeting.ToggleIrrelevantFlag();

        await dissertationMeetingRepository.UpdateAsync(dissertationMeeting);

        return Unit.Value;
    }
}
