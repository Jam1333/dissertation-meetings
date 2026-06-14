using FluentValidation;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Create;

internal sealed class CreateTranscriptJobCommandValidator : AbstractValidator<CreateTranscriptJobCommand>
{
    private static readonly IReadOnlyList<string> AllowedExtensions = [".mp3", ".wav"];

    public CreateTranscriptJobCommandValidator()
    {
        RuleFor(c => c.AudioFile)
            .Must(af => AllowedExtensions.Contains(Path.GetExtension(af.FileName)))
            .WithMessage("Audio file extension is not allowed (allowed extensions: .mp3, .wav)");
    }
}
