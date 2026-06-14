using DissertationMeetings.Domain.ResultPattern;
using Mediator;
using System.Windows.Input;

namespace DissertationMeetings.Application.Researchers.Commands.ToggleIrrelevant;

public record ToggleResearcherIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
