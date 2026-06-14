using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Delete;

public record DeleteDissertationMeetingResultCommand(Guid Id) : ICommand<Result<Unit>>;
