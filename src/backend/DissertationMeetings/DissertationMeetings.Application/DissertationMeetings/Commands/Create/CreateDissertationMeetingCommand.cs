using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Create;

public record CreateDissertationMeetingCommand(
    string Topic,
    string DissertationType,
    string DefencePlace,
    Guid ApplicantId,
    Guid CouncilSpecialityId,
    DateTime DefenceDateTime) : ICommand<Result<Guid>>;
