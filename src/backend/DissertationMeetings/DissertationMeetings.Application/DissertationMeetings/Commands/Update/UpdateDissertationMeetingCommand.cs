using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Update;

public record UpdateDissertationMeetingCommand(
    Guid Id,
    string Topic, 
    string DissertationType, 
    string DefencePlace, 
    DateTime DefenceDateTime) : ICommand<Result<Unit>>;
