using FluentValidation;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Update;

internal sealed class UpdateMeetingMemberRoleCommandValidator : AbstractValidator<UpdateMeetingMemberRoleCommand>
{
    public UpdateMeetingMemberRoleCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
