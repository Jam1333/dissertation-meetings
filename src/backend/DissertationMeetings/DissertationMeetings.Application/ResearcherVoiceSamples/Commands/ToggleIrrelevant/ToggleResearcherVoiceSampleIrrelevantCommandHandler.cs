using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.ToggleIrrelevant;

internal sealed class ToggleResearcherVoiceSampleIrrelevantCommandHandler(
    IResearcherVoiceSampleRepository researcherVoiceSampleRepository) : ICommandHandler<ToggleResearcherVoiceSampleIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleResearcherVoiceSampleIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ResearcherVoiceSample? researcherVoiceSample = await researcherVoiceSampleRepository.GetByIdAsync(command.Id);

        if (researcherVoiceSample is null)
        {
            return ResearcherVoiceSampleErrors.NotFound(command.Id);
        }

        researcherVoiceSample.ToggleIrrelevantFlag();

        await researcherVoiceSampleRepository.UpdateAsync(researcherVoiceSample);

        return Unit.Value;
    }
}
