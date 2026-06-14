using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateContact;

public record UpdateResearcherContactCommand(
    Guid Id,
    string? PhoneNumber, 
    string? Address) : ICommand<Result<Unit>>;
