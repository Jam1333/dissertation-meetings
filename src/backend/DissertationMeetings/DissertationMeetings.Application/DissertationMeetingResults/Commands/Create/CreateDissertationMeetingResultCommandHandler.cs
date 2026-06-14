using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Create;

internal sealed class CreateDissertationMeetingResultCommandHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository,
    IDissertationMeetingRepository dissertationMeetingRepository) : ICommandHandler<CreateDissertationMeetingResultCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateDissertationMeetingResultCommand command, CancellationToken cancellationToken)
    {
        bool dissertationMeetingExists = await dissertationMeetingRepository.ExistsByIdAsync(command.DissertationMeetingId);

        if (!dissertationMeetingExists)
        {
            return DissertationMeetingErrors.NotFound(command.DissertationMeetingId);
        }

        var dissertationMeetingResult = DissertationMeetingResult.Create(
            command.DissertationMeetingId,
            command.PositiveVotes,
            command.NegativeVotes);

        await dissertationMeetingResultRepository.CreateAsync(dissertationMeetingResult);

        return dissertationMeetingResult.Id;
    }
}
