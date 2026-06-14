using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.Create;

internal sealed class CreateResearcherCommandHandler(
    IResearcherRepository researcherRepository) : ICommandHandler<CreateResearcherCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateResearcherCommand command, CancellationToken cancellationToken)
    {
        var researcher = Researcher.Create(
            command.Name,
            command.Surname,
            command.Patronymic,
            command.PhoneNumber,
            command.Address);

        await researcherRepository.CreateAsync(researcher);

        return researcher.Id;
    }
}
