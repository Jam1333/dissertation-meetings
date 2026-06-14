using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.Delete;

internal sealed class DeleteExpertVoiceSampleCommandHandler(
    IExpertVoiceSampleRepository expertVoiceSampleRepository) : ICommandHandler<DeleteExpertVoiceSampleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteExpertVoiceSampleCommand command, CancellationToken cancellationToken)
    {
        bool expertVoiceSampleExists = await expertVoiceSampleRepository.ExistsByIdAsync(command.Id);

        if (!expertVoiceSampleExists)
        {
            return ExpertVoiceSampleErrors.NotFound(command.Id);
        }

        await expertVoiceSampleRepository.DeleteAsync(command.Id);

        return Unit.Value;
    }
}
