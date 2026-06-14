using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Delete;

public record DeleteScienceFieldCommand(Guid Id) : ICommand<Result<Unit>>;
