using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.UpdateInformation;

public record UpdateExpertInformationCommand(
    Guid Id,
    string Name,
    string Surname,
    string Patronymic,
    string? Degree) : ICommand<Result<Unit>>;
