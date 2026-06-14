using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Create;

public record CreateScientificSpecialitiesGroupCommand(
    string Cipher,
    string Name,
    Guid ScienceFieldId) : ICommand<Result<Guid>>;
