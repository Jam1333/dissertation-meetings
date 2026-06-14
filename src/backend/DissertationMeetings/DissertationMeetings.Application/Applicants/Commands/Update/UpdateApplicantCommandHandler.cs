using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.Update;

internal sealed class UpdateApplicantCommandHandler(
    IApplicantRepository applicantRepository) : ICommandHandler<UpdateApplicantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateApplicantCommand command, CancellationToken cancellationToken)
    {
        Applicant? applicant = await applicantRepository.GetByIdAsync(command.Id);

        if (applicant is null)
        {
            return ApplicantErrors.NotFound(command.Id);
        }

        applicant.UpdateDegree(command.Degree);

        await applicantRepository.UpdateAsync(applicant);

        return Unit.Value;
    }
}
