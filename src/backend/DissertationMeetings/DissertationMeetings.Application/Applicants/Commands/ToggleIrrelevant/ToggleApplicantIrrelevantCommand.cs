using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.ToggleIrrelevant;

public record ToggleApplicantIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
