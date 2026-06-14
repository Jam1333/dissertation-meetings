using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.Create;

internal class CreateExpertCommandHandler(
    IExpertRepository expertRepository) : ICommandHandler<CreateExpertCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateExpertCommand command, CancellationToken cancellationToken)
    {
        var expert = Expert.Create(
            command.Name,
            command.Surname,
            command.Patronymic,
            command.Degree,
            command.PhoneNumber,
            command.Address);

        await expertRepository.CreateAsync(expert);

        return expert.Id;
    }
}
