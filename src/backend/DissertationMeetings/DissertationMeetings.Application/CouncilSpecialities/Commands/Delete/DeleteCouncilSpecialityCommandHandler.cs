using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.Delete;

internal sealed class DeleteCouncilSpecialityCommandHandler(
    ICouncilSpecialityRepository councilSpecialityRepository) : ICommandHandler<DeleteCouncilSpecialityCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteCouncilSpecialityCommand command, CancellationToken cancellationToken)
    {
        CouncilSpeciality? councilSpeciality = await councilSpecialityRepository.GetByIdAsync(command.Id);

        if (councilSpeciality is null)
        {
            return CouncilSpecialityErrors.NotFound(command.Id);
        }

        await councilSpecialityRepository.DeleteAsync(councilSpeciality);

        return Unit.Value;
    }
}
