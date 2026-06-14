using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.ToggleIrrelevant;

internal sealed class ToggleScientificSpecialitiesGroupIrrelevantCommandHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository) : ICommandHandler<ToggleScientificSpecialitiesGroupIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleScientificSpecialitiesGroupIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ScientificSpecialitiesGroup? scientificSpecialitiesGroup = await scientificSpecialitiesGroupRepository.GetByIdAsync(command.Id);

        if (scientificSpecialitiesGroup is null)
        {
            return ScientificSpecialitiesGroupErrors.NotFound(command.Id);
        }

        scientificSpecialitiesGroup.ToggleIrrelevantFlag();
        await scientificSpecialitiesGroupRepository.UpdateAsync(scientificSpecialitiesGroup);

        return Unit.Value;
    }
}
