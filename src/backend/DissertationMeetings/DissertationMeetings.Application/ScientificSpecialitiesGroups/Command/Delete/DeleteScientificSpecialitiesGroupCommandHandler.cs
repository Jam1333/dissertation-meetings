using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Delete;

internal sealed class DeleteScientificSpecialitiesGroupCommandHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository)
    : ICommandHandler<DeleteScientificSpecialitiesGroupCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteScientificSpecialitiesGroupCommand command, CancellationToken cancellationToken)
    {
        ScientificSpecialitiesGroup? scientificSpecialitiesGroup = await scientificSpecialitiesGroupRepository.GetByIdAsync(command.Id);

        if (scientificSpecialitiesGroup is null)
        {
            return ScientificSpecialitiesGroupErrors.NotFound(command.Id);
        }

        await scientificSpecialitiesGroupRepository.DeleteAsync(scientificSpecialitiesGroup);

        return Unit.Value;
    }
}
