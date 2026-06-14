using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Update;

internal sealed class UpdateDissertationMeetingResultCommandHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository) : ICommandHandler<UpdateDissertationMeetingResultCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateDissertationMeetingResultCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingResult? dissertationMeetingResult = await dissertationMeetingResultRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingResult is null)
        {
            return DissertationMeetingResultErrors.NotFound(command.Id);
        }

        dissertationMeetingResult.UpdateInformation(
            command.PositiveVotes,
            command.NegativeVotes);

        await dissertationMeetingResultRepository.UpdateAsync(dissertationMeetingResult);

        return Unit.Value;
    }
}
