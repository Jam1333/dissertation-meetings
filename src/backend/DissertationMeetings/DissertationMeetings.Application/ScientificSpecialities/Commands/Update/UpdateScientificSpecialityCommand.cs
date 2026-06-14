using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Update;

public record UpdateScientificSpecialityCommand(
    Guid Id, 
    string Name) : ICommand<Result<Unit>>;
