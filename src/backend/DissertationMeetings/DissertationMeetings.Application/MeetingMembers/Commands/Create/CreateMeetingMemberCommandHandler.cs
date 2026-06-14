using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Create;

internal sealed class CreateMeetingMemberCommandHandler(
    IMeetingMemberRepository meetingMemberRepository,
    IDissertationMeetingRepository dissertationMeetingRepository,
    ICouncilMemberRepository councilMemberRepository,
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : ICommandHandler<CreateMeetingMemberCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateMeetingMemberCommand command, CancellationToken cancellationToken)
    {
        bool dissertationMeetingExists = await dissertationMeetingRepository.ExistsByIdAsync(command.DissertationMeetingId);

        if (!dissertationMeetingExists)
        {
            return DissertationMeetingErrors.NotFound(command.DissertationMeetingId);
        }

        bool councilMemberExists = await councilMemberRepository.ExistsByIdAsync(command.CouncilMemberId);

        if (!councilMemberExists)
        {
            return CouncilMemberErrors.NotFound(command.CouncilMemberId);
        }

        bool meetingMemberRoleExists = await meetingMemberRoleRepository.ExistsByIdAsync(command.MeetingMemberRoleId);

        if (!meetingMemberRoleExists)
        {
            return MeetingMemberRoleErrors.NotFound(command.MeetingMemberRoleId);
        }

        var meetingMember = MeetingMember.Create(
            command.CouncilMemberId,
            command.DissertationMeetingId,
            Enum.Parse<PresenceStatus>(command.PresenceStatus),
            Enum.Parse<ParticipationStatus>(command.ParticipationStatus),
            command.MeetingMemberRoleId);

        await meetingMemberRepository.CreateAsync(meetingMember);

        return meetingMember.Id;
    }
}
