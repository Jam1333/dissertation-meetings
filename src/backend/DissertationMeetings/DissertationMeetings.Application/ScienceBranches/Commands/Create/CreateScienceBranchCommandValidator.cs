using FluentValidation;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Create;

internal sealed class CreateScienceBranchCommandValidator : AbstractValidator<CreateScienceBranchCommand>
{
    public CreateScienceBranchCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
