using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Create;

public record CreateScientificSpecialityCommand(
    string Cipher, 
    string Name, 
    Guid ScietificSpecialitiesGroupId) : ICommand<Result<Guid>>;
