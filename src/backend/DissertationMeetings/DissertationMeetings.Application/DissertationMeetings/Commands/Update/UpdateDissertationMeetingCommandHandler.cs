using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Update;

internal sealed class UpdateDissertationMeetingCommandHandler(
    IDissertationMeetingRepository dissertationMeetingRepository) : ICommandHandler<UpdateDissertationMeetingCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateDissertationMeetingCommand command, CancellationToken cancellationToken)
    {
        DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(command.Id);

        if (dissertationMeeting is null)
        {
            return DissertationMeetingErrors.NotFound(command.Id);
        }

        dissertationMeeting.UpdateInformation(
            command.Topic,
            command.DissertationType,
            command.DefencePlace,
            command.DefenceDateTime);

        await dissertationMeetingRepository.UpdateAsync(dissertationMeeting);

        return Unit.Value;
    }
}
