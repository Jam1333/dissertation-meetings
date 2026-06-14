using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Delete;

internal sealed class DeleteResearcherVoiceSampleCommandHandler(
    IResearcherVoiceSampleRepository researcherVoiceSampleRepository) : ICommandHandler<DeleteResearcherVoiceSampleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteResearcherVoiceSampleCommand command, CancellationToken cancellationToken)
    {
        bool researcherVoiceSampleExists = await researcherVoiceSampleRepository.ExistsByIdAsync(command.Id);

        if (!researcherVoiceSampleExists)
        {
            return ResearcherVoiceSampleErrors.NotFound(command.Id);
        }

        await researcherVoiceSampleRepository.DeleteAsync(command.Id);

        return Unit.Value;
    }
}
