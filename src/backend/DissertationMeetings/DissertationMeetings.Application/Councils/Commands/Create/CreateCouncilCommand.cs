using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.Create;

public record CreateCouncilCommand(
    string Cipher, 
    string Name, 
    string Address) : ICommand<Result<Guid>>;
