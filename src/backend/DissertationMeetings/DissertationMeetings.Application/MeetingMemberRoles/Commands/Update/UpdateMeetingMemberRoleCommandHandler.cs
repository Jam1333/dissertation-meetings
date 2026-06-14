using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Update;

internal sealed class UpdateMeetingMemberRoleCommandHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : ICommandHandler<UpdateMeetingMemberRoleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateMeetingMemberRoleCommand command, CancellationToken cancellationToken)
    {
        MeetingMemberRole? meetingMemberRole = await meetingMemberRoleRepository.GetByIdAsync(command.Id);

        if (meetingMemberRole is null)
        {
            return MeetingMemberRoleErrors.NotFound(command.Id);
        }

        meetingMemberRole.UpdateName(command.Name);

        await meetingMemberRoleRepository.UpdateAsync(meetingMemberRole);

        return Unit.Value;
    }
}
