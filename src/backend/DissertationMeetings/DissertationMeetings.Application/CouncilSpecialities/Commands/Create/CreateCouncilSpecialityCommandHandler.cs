using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.Create;

internal sealed class CreateCouncilSpecialityCommandHandler(
    ICouncilSpecialityRepository councilSpecialityRepository,
    ICouncilRepository councilRepository,
    ISpecialityScienceBranchRepository specialityScienceBranchRepository) : ICommandHandler<CreateCouncilSpecialityCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCouncilSpecialityCommand command, CancellationToken cancellationToken)
    {
        bool councilExists = await councilRepository.ExistsByIdAsync(command.CouncilId);

        if (!councilExists)
        {
            return CouncilErrors.NotFound(command.CouncilId);
        }

        bool specialityScienceBranchExists = await specialityScienceBranchRepository.ExistsByIdAsync(command.SpecialityScienceBranchId);

        if (!specialityScienceBranchExists)
        {
            return SpecialityScienceBranchErrors.NotFound(command.SpecialityScienceBranchId);
        }

        var councilSpeciality = CouncilSpeciality.Create(
            command.CouncilId, 
            command.SpecialityScienceBranchId);

        await councilSpecialityRepository.CreateAsync(councilSpeciality);

        return councilSpeciality.Id;
    }
}
