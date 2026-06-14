using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Update;

public record UpdateScientificSpecialitiesGroupCommand(
    Guid Id,
    string Name) : ICommand<Result<Unit>>;
