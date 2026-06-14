using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.ToggleIrrelevant;

public record ToggleScientificSpecialityIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
