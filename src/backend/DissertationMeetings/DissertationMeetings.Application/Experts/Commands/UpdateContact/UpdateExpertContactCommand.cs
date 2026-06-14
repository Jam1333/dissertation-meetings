using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.UpdateContact;

public record UpdateExpertContactCommand(
    Guid Id,
    string? PhoneNumber, 
    string? Address) : ICommand<Result<Unit>>;
