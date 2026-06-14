using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.ToggleIrrelevant;

internal sealed class ToggleResearcherIrrelevantCommandHandler(
    IResearcherRepository researcherRepository) : ICommandHandler<ToggleResearcherIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleResearcherIrrelevantCommand command, CancellationToken cancellationToken)
    {
        Researcher? researcher = await researcherRepository.GetByIdAsync(command.Id);

        if (researcher is null)
        {
            return ResearcherErrors.NotFound(command.Id);
        }

        researcher.ToggleIrrelevantFlag();

        await researcherRepository.UpdateAsync(researcher);

        return Unit.Value;
    }
}
