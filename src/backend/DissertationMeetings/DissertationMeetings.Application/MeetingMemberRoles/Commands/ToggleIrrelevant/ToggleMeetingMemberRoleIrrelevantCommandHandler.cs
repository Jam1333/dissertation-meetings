using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.ToggleIrrelevant;

internal sealed class ToggleMeetingMemberRoleIrrelevantCommandHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : ICommandHandler<ToggleMeetingMemberRoleIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleMeetingMemberRoleIrrelevantCommand command, CancellationToken cancellationToken)
    {
        MeetingMemberRole? meetingMemberRole = await meetingMemberRoleRepository.GetByIdAsync(command.Id);

        if (meetingMemberRole is null)
        {
            return MeetingMemberRoleErrors.NotFound(command.Id);
        }

        meetingMemberRole.ToggleIrrelevantFlag();

        await meetingMemberRoleRepository.UpdateAsync(meetingMemberRole);

        return Unit.Value;
    }
}
