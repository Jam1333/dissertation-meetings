using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Create;

public record CreateDissertationMeetingResultCommand(
    int PositiveVotes, 
    int NegativeVotes, 
    Guid DissertationMeetingId) : ICommand<Result<Guid>>;
