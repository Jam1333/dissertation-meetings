using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Create;

internal sealed class CreateDissertationMeetingCommandValidator : AbstractValidator<CreateDissertationMeetingCommand>
{
    public CreateDissertationMeetingCommandValidator()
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
