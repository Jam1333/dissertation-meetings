using DissertationMeetings.Domain.ResultPattern;
using FluentValidation;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Create;

internal sealed class CreateMeetingMemberRoleCommandValidator : AbstractValidator<CreateMeetingMemberRoleCommand>
{
    public CreateMeetingMemberRoleCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
