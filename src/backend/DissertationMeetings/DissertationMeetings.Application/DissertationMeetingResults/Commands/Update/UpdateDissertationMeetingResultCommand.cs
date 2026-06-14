using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Update;

public record UpdateDissertationMeetingResultCommand(
    Guid Id, 
    int PositiveVotes, 
    int NegativeVotes) : ICommand<Result<Unit>>;
