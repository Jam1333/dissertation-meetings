using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateInformation;

public record UpdateResearcherInformationCommand(
    Guid Id,
    string Name, 
    string Surname, 
    string Patronymic) : ICommand<Result<Unit>>;
