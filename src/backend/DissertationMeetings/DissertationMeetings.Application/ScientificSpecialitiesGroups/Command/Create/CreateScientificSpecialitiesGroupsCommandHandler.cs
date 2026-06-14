using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Create;

internal sealed class CreateScientificSpecialitiesGroupsCommandHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository,
    IScienceFieldRepository scienceFieldRepository)
    : ICommandHandler<CreateScientificSpecialitiesGroupCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateScientificSpecialitiesGroupCommand command, CancellationToken cancellationToken)
    {
        bool existsWithCipher = await scientificSpecialitiesGroupRepository.ExistsByCipherAsync(command.Cipher);

        if (existsWithCipher)
        {
            return ScientificSpecialitiesGroupErrors.ExistsWithCipher(command.Cipher);
        }

        bool scienceFieldExists = await scienceFieldRepository.ExistsByIdAsync(command.ScienceFieldId);

        if (!scienceFieldExists)
        {
            return ScienceFieldErrors.NotFound(command.ScienceFieldId);
        }

        var scientificSpecialitiesGroup = ScientificSpecialitiesGroup.Create(
            command.Cipher,
            command.Name,
            command.ScienceFieldId);

        await scientificSpecialitiesGroupRepository.CreateAsync(scientificSpecialitiesGroup);

        return scientificSpecialitiesGroup.Id;
    }
}
