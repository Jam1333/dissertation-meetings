using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.UpdateInformation;

public record UpdateCouncilInformationCommand(
    Guid Id,
    string Cipher, 
    string Name, 
    string Address) : ICommand<Result<Unit>>;
