using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Delete;

public record DeleteScientificSpecialitiesGroupCommand(Guid Id) : ICommand<Result<Unit>>;
