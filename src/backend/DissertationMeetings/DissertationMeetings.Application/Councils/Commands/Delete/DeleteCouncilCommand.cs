using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.Delete;

public record DeleteCouncilCommand(Guid Id) : ICommand<Result<Unit>>;
