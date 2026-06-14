using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.Create;

internal sealed class UploadExpertVoiceSampleCommandHandler(
    IExpertVoiceSampleRepository expertVoiceSampleRepository,
    IExpertRepository expertRepository) : ICommandHandler<UploadExpertVoiceSampleCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(UploadExpertVoiceSampleCommand command, CancellationToken cancellationToken)
    {
        bool expertExists = await expertRepository.ExistsByIdAsync(command.ExpertId);

        if (!expertExists)
        {
            return ExpertErrors.NotFound(command.ExpertId);
        }

        var expertVoiceSample = ExpertVoiceSample.Create(
            command.File.FileName, 
            await command.File.ReadAllBytesAsync(),
            command.ExpertId);

        await expertVoiceSampleRepository.CreateAsync(expertVoiceSample);

        return expertVoiceSample.Id;
    }
}
