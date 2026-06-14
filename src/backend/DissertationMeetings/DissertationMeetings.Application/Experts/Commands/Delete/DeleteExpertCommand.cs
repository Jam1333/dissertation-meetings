using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.Delete;

public record DeleteExpertCommand(Guid Id) : ICommand<Result<Unit>>;
