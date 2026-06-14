using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Delete;

internal sealed class DeleteScientificSpecialityCommandHandler(
    IScientificSpecialityRepository scientificSpecialityRepository) : ICommandHandler<DeleteScientificSpecialityCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteScientificSpecialityCommand command, CancellationToken cancellationToken)
    {
        ScientificSpeciality? scientificSpeciality = await scientificSpecialityRepository.GetByIdAsync(command.Id);

        if (scientificSpeciality is null)
        {
            return ScientificSpecialityErrors.NotFound(command.Id);
        }

        await scientificSpecialityRepository.DeleteAsync(scientificSpeciality);

        return Unit.Value;
    }
}
