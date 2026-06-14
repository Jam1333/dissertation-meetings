using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Create;

public record CreateTranscriptJobCommand(
    FileRequest AudioFile,
    bool WithTextUpgrade,
    bool WithSpeakerAssignation,
    Guid DissertationMeetingId) : ICommand<Result<Guid>>;
