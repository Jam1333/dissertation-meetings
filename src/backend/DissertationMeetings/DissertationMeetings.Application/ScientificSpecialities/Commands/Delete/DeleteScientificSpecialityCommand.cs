using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Delete;

public record DeleteScientificSpecialityCommand(Guid Id) : ICommand<Result<Unit>>;
