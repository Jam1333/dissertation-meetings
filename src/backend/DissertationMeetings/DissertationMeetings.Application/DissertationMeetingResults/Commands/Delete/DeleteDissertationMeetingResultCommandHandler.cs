using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Delete;

internal sealed class DeleteDissertationMeetingResultCommandHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository) : ICommandHandler<DeleteDissertationMeetingResultCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteDissertationMeetingResultCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingResult? dissertationMeetingResult = await dissertationMeetingResultRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingResult is null)
        {
            return DissertationMeetingResultErrors.NotFound(command.Id);
        }

        await dissertationMeetingResultRepository.DeleteAsync(dissertationMeetingResult);

        return Unit.Value;
    }
}
