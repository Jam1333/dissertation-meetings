using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.ToggleIrrelevant;

public record ToggleTranscriptJobIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
