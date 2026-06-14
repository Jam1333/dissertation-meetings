using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.ToggleIrrelevant;

internal sealed class ToggleScientificSpecialityIrrelevantCommandHandler(
    IScientificSpecialityRepository scientificSpecialityRepository) : ICommandHandler<ToggleScientificSpecialityIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleScientificSpecialityIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ScientificSpeciality? scientificSpeciality = await scientificSpecialityRepository.GetByIdAsync(command.Id);

        if (scientificSpeciality is null)
        {
            return ScientificSpecialityErrors.NotFound(command.Id);
        }

        scientificSpeciality.ToggleIrrelevantFlag();
        await scientificSpecialityRepository.UpdateAsync(scientificSpeciality);

        return Unit.Value;
    }
}
