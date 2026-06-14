using FluentValidation;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Update;

internal sealed class UpdateCouncilMemberRoleCommandValidator : AbstractValidator<UpdateCouncilMemberRoleCommand>
{
    public UpdateCouncilMemberRoleCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
