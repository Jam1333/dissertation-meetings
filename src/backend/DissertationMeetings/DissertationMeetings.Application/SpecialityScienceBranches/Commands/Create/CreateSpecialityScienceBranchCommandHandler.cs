using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.Create;

internal sealed class CreateSpecialityScienceBranchCommandHandler(
    ISpecialityScienceBranchRepository specialityScienceBranchRepository,
    IScientificSpecialityRepository scientificSpecialityRepository,
    IScienceBranchRepository scienceBranchRepository) : ICommandHandler<CreateSpecialityScienceBranchCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateSpecialityScienceBranchCommand command, CancellationToken cancellationToken)
    {
        bool scientificSpecialityExists = await scientificSpecialityRepository.ExistsByIdAsync(command.ScientificSpecialityId);

        if (!scientificSpecialityExists) 
        {
            return ScientificSpecialityErrors.NotFound(command.ScientificSpecialityId);
        }

        bool scienceBranchExists = await scienceBranchRepository.ExistsByIdAsync(command.ScienceBranchId);

        if (!scienceBranchExists) 
        {
            return ScienceBranchErrors.NotFound(command.ScienceBranchId);
        }

        var specialityScienceBranch = SpecialityScienceBranch.Create(
            command.ScienceBranchId,
            command.ScientificSpecialityId);

        await specialityScienceBranchRepository.CreateAsync(specialityScienceBranch);

        return specialityScienceBranch.Id;
    }
}
