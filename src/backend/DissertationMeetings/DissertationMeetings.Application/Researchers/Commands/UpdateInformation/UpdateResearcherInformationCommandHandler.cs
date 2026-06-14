using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateInformation;

internal sealed class UpdateResearcherInformationCommandHandler(
    IResearcherRepository researcherRepository) : ICommandHandler<UpdateResearcherInformationCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateResearcherInformationCommand command, CancellationToken cancellationToken)
    {
        Researcher? researcher = await researcherRepository.GetByIdAsync(command.Id);

        if (researcher is null)
        {
            return ResearcherErrors.NotFound(command.Id);
        }

        researcher.UpdatePersonalInformation(
            command.Name, 
            command.Surname, 
            command.Patronymic);

        await researcherRepository.UpdateAsync(researcher);

        return Unit.Value;
    }
}
