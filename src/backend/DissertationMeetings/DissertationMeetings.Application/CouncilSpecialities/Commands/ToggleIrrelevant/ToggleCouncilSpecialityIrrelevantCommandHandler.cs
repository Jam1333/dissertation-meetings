using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.ToggleIrrelevant;

internal sealed class ToggleCouncilSpecialityIrrelevantCommandHandler(
    ICouncilSpecialityRepository councilSpecialityRepository) : ICommandHandler<ToggleCouncilSpecialityIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleCouncilSpecialityIrrelevantCommand command, CancellationToken cancellationToken)
    {
        CouncilSpeciality? councilSpeciality = await councilSpecialityRepository.GetByIdAsync(command.Id);

        if (councilSpeciality is null)
        {
            return CouncilSpecialityErrors.NotFound(command.Id);
        }

        councilSpeciality.ToggleIrrelevantFlag();

        await councilSpecialityRepository.UpdateAsync(councilSpeciality);

        return Unit.Value;
    }
}
