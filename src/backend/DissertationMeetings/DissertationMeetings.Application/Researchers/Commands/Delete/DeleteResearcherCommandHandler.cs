using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.Delete;

internal sealed class DeleteResearcherCommandHandler(
    IResearcherRepository researcherRepository) : ICommandHandler<DeleteResearcherCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteResearcherCommand command, CancellationToken cancellationToken)
    {
        Researcher? researcher = await researcherRepository.GetByIdAsync(command.Id);

        if (researcher is null)
        {
            return ResearcherErrors.NotFound(command.Id);
        }

        await researcherRepository.DeleteAsync(researcher);

        return Unit.Value;
    }
}
