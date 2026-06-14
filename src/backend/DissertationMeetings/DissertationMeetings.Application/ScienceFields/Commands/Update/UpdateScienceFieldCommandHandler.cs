using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Update;

internal class UpdateScienceFieldCommandHandler(
    IScienceFieldRepository scienceFieldRepository) : ICommandHandler<UpdateScienceFieldCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateScienceFieldCommand command, CancellationToken cancellationToken)
    {
        ScienceField? scienceField = await scienceFieldRepository.GetByIdAsync(command.Id);

        if (scienceField is null)
        {
            return ScienceFieldErrors.NotFound(command.Id);
        }

        scienceField.UpdateName(command.Name);

        await scienceFieldRepository.UpdateAsync(scienceField);

        return Unit.Value;
    }
}
