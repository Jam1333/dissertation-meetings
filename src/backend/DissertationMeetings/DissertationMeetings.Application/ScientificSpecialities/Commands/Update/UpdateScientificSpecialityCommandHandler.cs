using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Update;

internal sealed class UpdateScientificSpecialityCommandHandler(
    IScientificSpecialityRepository scientificSpecialityRepository) : ICommandHandler<UpdateScientificSpecialityCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateScientificSpecialityCommand command, CancellationToken cancellationToken)
    {
        ScientificSpeciality? scientificSpeciality = await scientificSpecialityRepository.GetByIdAsync(command.Id);

        if (scientificSpeciality is null)
        {
            return ScientificSpecialityErrors.NotFound(command.Id);
        }

        scientificSpeciality.UpdateName(command.Name);
        await scientificSpecialityRepository.UpdateAsync(scientificSpeciality);

        return Unit.Value;
    }
}
