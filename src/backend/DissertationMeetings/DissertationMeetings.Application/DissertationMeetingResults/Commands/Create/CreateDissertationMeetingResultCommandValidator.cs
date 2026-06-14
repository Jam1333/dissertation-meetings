using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Create;

internal sealed class CreateDissertationMeetingResultCommandValidator : AbstractValidator<CreateDissertationMeetingResultCommand>
{
    public CreateDissertationMeetingResultCommandValidator()
    {
        RuleFor(c => c.PositiveVotes)
            .GreaterThanOrEqualTo(0);

        RuleFor(c => c.NegativeVotes)
            .GreaterThanOrEqualTo(0);
    }
}
