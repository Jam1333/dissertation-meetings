using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Delete;

internal sealed class DeleteMeetingMemberRoleCommandHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : ICommandHandler<DeleteMeetingMemberRoleCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteMeetingMemberRoleCommand command, CancellationToken cancellationToken)
    {
        MeetingMemberRole? meetingMemberRole = await meetingMemberRoleRepository.GetByIdAsync(command.Id);

        if (meetingMemberRole is null)
        {
            return MeetingMemberRoleErrors.NotFound(command.Id);
        }

        await meetingMemberRoleRepository.DeleteAsync(meetingMemberRole);

        return Unit.Value;
    }
}
