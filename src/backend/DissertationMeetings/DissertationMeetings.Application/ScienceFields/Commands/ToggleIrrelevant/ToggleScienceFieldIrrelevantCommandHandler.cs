using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.ToggleIrrelevant;

internal sealed class ToggleScienceFieldIrrelevantCommandHandler(
    IScienceFieldRepository scienceFieldRepository) : ICommandHandler<ToggleScienceFieldIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleScienceFieldIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ScienceField? scienceField = await scienceFieldRepository.GetByIdAsync(command.Id);

        if (scienceField is null)
        {
            return ScienceFieldErrors.NotFound(command.Id);
        }

        scienceField.ToggleIrrelevantFlag();
        await scienceFieldRepository.UpdateAsync(scienceField);

        return Unit.Value;
    }
}
