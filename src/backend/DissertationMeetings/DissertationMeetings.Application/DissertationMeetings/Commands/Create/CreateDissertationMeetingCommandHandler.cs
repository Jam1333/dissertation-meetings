using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Create;

internal sealed class CreateDissertationMeetingCommandHandler(
    IDissertationMeetingRepository dissertationMeetingRepository,
    ICouncilSpecialityRepository councilSpecialityRepository,
    IApplicantRepository applicantRepository) : ICommandHandler<CreateDissertationMeetingCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateDissertationMeetingCommand command, CancellationToken cancellationToken)
    {
        bool councilSpecialityExists = await councilSpecialityRepository.ExistsByIdAsync(command.CouncilSpecialityId);

        if (!councilSpecialityExists)
        {
            return CouncilSpecialityErrors.NotFound(command.CouncilSpecialityId);
        }

        bool applicantExists = await applicantRepository.ExistsByIdAsync(command.ApplicantId);

        if (!applicantExists)
        {
            return ApplicantErrors.NotFound(command.ApplicantId);
        }

        var dissertationMeeting = DissertationMeeting.Create(
            command.Topic,
            command.DissertationType,
            command.DefencePlace,
            command.ApplicantId,
            command.CouncilSpecialityId,
            command.DefenceDateTime);

        await dissertationMeetingRepository.CreateAsync(dissertationMeeting);

        return dissertationMeeting.Id;
    }
}
