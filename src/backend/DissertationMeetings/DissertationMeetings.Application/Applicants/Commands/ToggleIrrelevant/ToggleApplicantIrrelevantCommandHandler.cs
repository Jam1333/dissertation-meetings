using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.ToggleIrrelevant;

internal sealed class ToggleApplicantIrrelevantCommandHandler(
    IApplicantRepository applicantRepository) : ICommandHandler<ToggleApplicantIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleApplicantIrrelevantCommand command, CancellationToken cancellationToken)
    {
        Applicant? applicant = await applicantRepository.GetByIdAsync(command.Id);

        if (applicant is null)
        {
            return ApplicantErrors.NotFound(command.Id);
        }

        applicant.ToggleIrrelevantFlag();

        await applicantRepository.UpdateAsync(applicant);

        return Unit.Value;
    }
}
