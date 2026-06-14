using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Delete;

internal sealed class DeleteScienceFieldCommandHandler(
    IScienceFieldRepository scienceFieldRepository) : ICommandHandler<DeleteScienceFieldCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteScienceFieldCommand command, CancellationToken cancellationToken)
    {
        ScienceField? scienceField = await scienceFieldRepository.GetByIdAsync(command.Id);

        if (scienceField is null)
        {
            return ScienceFieldErrors.NotFound(command.Id);
        }

        await scienceFieldRepository.DeleteAsync(scienceField);

        return Unit.Value;
    }
}
