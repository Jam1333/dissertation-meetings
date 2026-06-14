using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Create;

public record CreateScienceBranchCommand(
    string Name) : ICommand<Result<Guid>>;
