using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Create;

internal sealed class CreateScientificSpecialityCommandHandler(
    IScientificSpecialityRepository scientificSpecialityRepository,
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository) : ICommandHandler<CreateScientificSpecialityCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateScientificSpecialityCommand command, CancellationToken cancellationToken)
    {
        bool groupExists = await scientificSpecialitiesGroupRepository.ExistsByIdAsync(command.ScietificSpecialitiesGroupId);

        if (!groupExists)
        {
            return ScientificSpecialitiesGroupErrors.NotFound(command.ScietificSpecialitiesGroupId);
        }

        bool existsWithCipher = await scientificSpecialityRepository.ExistsByCipherAsync(command.Cipher);

        if (existsWithCipher) 
        {
            return ScientificSpecialityErrors.ExistsWithCipher(command.Cipher);
        }

        var scientificSpeciality = ScientificSpeciality.Create(
            command.Cipher, 
            command.Name, 
            command.ScietificSpecialitiesGroupId);

        await scientificSpecialityRepository.CreateAsync(scientificSpeciality);

        return scientificSpeciality.Id;
    }
}
