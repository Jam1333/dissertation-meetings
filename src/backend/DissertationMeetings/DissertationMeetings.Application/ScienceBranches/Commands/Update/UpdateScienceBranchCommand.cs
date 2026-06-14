using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Update;

public record UpdateScienceBranchCommand(
    Guid Id, 
    string Name) : ICommand<Result<Unit>>;
