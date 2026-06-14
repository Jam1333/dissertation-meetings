using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.Update;

internal sealed class UpdateDissertationMeetingResultCommandValidator : AbstractValidator<UpdateDissertationMeetingResultCommand>
{
    public UpdateDissertationMeetingResultCommandValidator()
    {
        RuleFor(c => c.PositiveVotes)
            .GreaterThanOrEqualTo(0);

        RuleFor(c => c.NegativeVotes)
            .GreaterThanOrEqualTo(0);
    }
}
