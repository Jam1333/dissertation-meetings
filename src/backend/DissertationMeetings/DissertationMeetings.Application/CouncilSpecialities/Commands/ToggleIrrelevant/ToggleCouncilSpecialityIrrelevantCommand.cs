using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.ToggleIrrelevant;

public record ToggleCouncilSpecialityIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
