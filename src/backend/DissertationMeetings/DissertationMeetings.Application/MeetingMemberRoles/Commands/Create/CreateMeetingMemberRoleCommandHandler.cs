using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Create;

internal sealed class CreateMeetingMemberRoleCommandHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : ICommandHandler<CreateMeetingMemberRoleCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateMeetingMemberRoleCommand command, CancellationToken cancellationToken)
    {
        var meetingMemberRole = MeetingMemberRole.Create(command.Name);

        await meetingMemberRoleRepository.CreateAsync(meetingMemberRole);

        return meetingMemberRole.Id;
    }
}
