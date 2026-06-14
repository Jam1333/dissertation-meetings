using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Delete;

public record DeleteScienceBranchCommand(Guid Id) : ICommand<Result<Unit>>;
