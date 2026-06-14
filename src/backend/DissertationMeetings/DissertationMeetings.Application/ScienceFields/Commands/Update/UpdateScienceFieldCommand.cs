using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Update;

public record UpdateScienceFieldCommand(Guid Id, string Name) : ICommand<Result<Unit>>;
