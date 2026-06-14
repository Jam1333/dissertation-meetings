using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Delete;

internal sealed class DeleteDissertationMeetingCommandHandler(
    IDissertationMeetingRepository dissertationMeetingRepository) : ICommandHandler<DeleteDissertationMeetingCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteDissertationMeetingCommand command, CancellationToken cancellationToken)
    {
        DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(command.Id);

        if (dissertationMeeting is null)
        {
            return DissertationMeetingErrors.NotFound(command.Id);
        }

        await dissertationMeetingRepository.DeleteAsync(dissertationMeeting);

        return Unit.Value;
    }
}
