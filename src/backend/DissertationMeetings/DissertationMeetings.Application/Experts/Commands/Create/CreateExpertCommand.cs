using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.Create;

public record CreateExpertCommand(
    string Name,
    string Surname,
    string Patronymic,
    string? Degree,
    string? PhoneNumber,
    string? Address) : ICommand<Result<Guid>>;
