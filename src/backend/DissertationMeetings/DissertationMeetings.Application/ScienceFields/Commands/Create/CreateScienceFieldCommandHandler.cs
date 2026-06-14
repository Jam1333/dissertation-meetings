using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Create;

internal sealed class CreateScienceFieldCommandHandler(
    IScienceFieldRepository scienceFieldRepository) : ICommandHandler<CreateScienceFieldCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateScienceFieldCommand command, CancellationToken cancellationToken)
    {
        bool exists = await scienceFieldRepository.ExistsByCipherAsync(command.Cipher);

        if (exists)
        {
            return ScienceFieldErrors.ExistsWithCipher(command.Cipher);
        }

        var scienceField = ScienceField.Create(command.Cipher, command.Name);

        await scienceFieldRepository.CreateAsync(scienceField);

        return scienceField.Id;
    }
}
