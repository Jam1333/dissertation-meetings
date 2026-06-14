using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Create;

internal sealed class CreateResearcherVoiceSampleCommandHandler(
    IResearcherVoiceSampleRepository researcherVoiceSampleRepository,
    IResearcherRepository researcherRepository) : ICommandHandler<CreateResearcherVoiceSampleCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateResearcherVoiceSampleCommand command, CancellationToken cancellationToken)
    {
        bool researcherExists = await researcherRepository.ExistsByIdAsync(command.ResearcherId);

        if (!researcherExists)
        {
            return ResearcherErrors.NotFound(command.ResearcherId);
        }

        var researcherVoiceSample = ResearcherVoiceSample.Create(
            command.File.FileName,
            await command.File.ReadAllBytesAsync(),
            command.ResearcherId);

        await researcherVoiceSampleRepository.CreateAsync(researcherVoiceSample);

        return researcherVoiceSample.Id;
    }
}
