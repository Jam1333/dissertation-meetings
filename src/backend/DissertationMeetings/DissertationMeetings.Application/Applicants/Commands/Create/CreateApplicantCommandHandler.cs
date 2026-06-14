using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.Create;

internal sealed class CreateApplicantCommandHandler(
    IApplicantRepository applicantRepository,
    IResearcherRepository researcherRepository) : ICommandHandler<CreateApplicantCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateApplicantCommand command, CancellationToken cancellationToken)
    {
        bool researcherExists = await researcherRepository.ExistsByIdAsync(command.ResearcherId);

        if (!researcherExists)
        {
            return ResearcherErrors.NotFound(command.ResearcherId);
        }

        var applicant = Applicant.Create(
            command.Degree,
            command.ResearcherId);

        await applicantRepository.CreateAsync(applicant);

        return applicant.Id;
    }
}
