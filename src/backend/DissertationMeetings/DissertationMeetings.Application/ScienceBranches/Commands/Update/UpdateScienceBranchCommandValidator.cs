using DissertationMeetings.Domain.Entities.ScienceBranches;
using FluentValidation;

namespace DissertationMeetings.Application.ScienceBranches.Commands.Update;

internal sealed class UpdateScienceBranchCommandValidator : AbstractValidator<UpdateScienceBranchCommand>
{
    public UpdateScienceBranchCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
