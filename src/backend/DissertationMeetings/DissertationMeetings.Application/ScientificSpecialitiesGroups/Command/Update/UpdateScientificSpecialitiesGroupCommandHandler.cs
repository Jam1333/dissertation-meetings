using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Update;

internal sealed class UpdateScientificSpecialitiesGroupCommandHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository)
    : ICommandHandler<UpdateScientificSpecialitiesGroupCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateScientificSpecialitiesGroupCommand command, CancellationToken cancellationToken)
    {
        ScientificSpecialitiesGroup? scientificSpecialitiesGroup = await scientificSpecialitiesGroupRepository.GetByIdAsync(command.Id);

        if (scientificSpecialitiesGroup is null)
        {
            return ScientificSpecialitiesGroupErrors.NotFound(command.Id);
        }

        scientificSpecialitiesGroup.UpdateName(command.Name);

        await scientificSpecialitiesGroupRepository.UpdateAsync(scientificSpecialitiesGroup);

        return Unit.Value;
    }
}
