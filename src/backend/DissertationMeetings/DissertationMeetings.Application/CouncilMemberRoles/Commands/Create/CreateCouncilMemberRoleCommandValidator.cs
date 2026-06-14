using FluentValidation;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.Create;

internal sealed class CreateCouncilMemberRoleCommandValidator : AbstractValidator<CreateCouncilMemberRoleCommand>
{
    public CreateCouncilMemberRoleCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
