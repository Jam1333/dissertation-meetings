using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.ToggleIrrelevant;

internal sealed class ToggleExpertVoiceSampleIrrelevantCommandHandler(
    IExpertVoiceSampleRepository expertVoiceSampleRepository) : ICommandHandler<ToggleExpertVoiceSampleIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleExpertVoiceSampleIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ExpertVoiceSample? expertVoiceSample = await expertVoiceSampleRepository.GetByIdAsync(command.Id);

        if (expertVoiceSample is null)
        {
            return ExpertVoiceSampleErrors.NotFound(command.Id);
        }

        expertVoiceSample.ToggleIrrelevantFlag();

        await expertVoiceSampleRepository.UpdateAsync(expertVoiceSample);

        return Unit.Value;
    }
}
