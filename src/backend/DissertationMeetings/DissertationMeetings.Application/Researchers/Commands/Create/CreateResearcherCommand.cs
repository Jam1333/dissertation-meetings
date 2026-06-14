using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.Create;

public record CreateResearcherCommand(
    string Name, 
    string Surname, 
    string Patronymic, 
    string? PhoneNumber, 
    string? Address) : ICommand<Result<Guid>>;
