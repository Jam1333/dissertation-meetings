using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.Delete;

public record DeleteSpecialityScienceBranchCommand(Guid Id) : ICommand<Result<Unit>>;
