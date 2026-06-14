using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Update;

internal sealed class UpdateDissertationMeetingCommandValidator : AbstractValidator<UpdateDissertationMeetingCommand>
{
    public UpdateDissertationMeetingCommandValidator()
    {
        RuleFor(c => c.Topic)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(c => c.DissertationType)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.DefencePlace)
            .NotEmpty()
            .MaximumLength(200);
    }
}
