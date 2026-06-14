using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateContact;

internal sealed class UpdateResearcherContactCommandHandler(
    IResearcherRepository researcherRepository) : ICommandHandler<UpdateResearcherContactCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateResearcherContactCommand command, CancellationToken cancellationToken)
    {
        Researcher? researcher = await researcherRepository.GetByIdAsync(command.Id);

        if (researcher is null)
        {
            return ResearcherErrors.NotFound(command.Id);
        }

        researcher.UpdateContactInformation(
            command.PhoneNumber, 
            command.Address);

        await researcherRepository.UpdateAsync(researcher);

        return Unit.Value;
    }
}
