using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.ToggleIrrelevant;

internal sealed class ToggleMeetingMemberIrrelevantCommandHandler(
    IMeetingMemberRepository meetingMemberRepository) : ICommandHandler<ToggleMeetingMemberIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleMeetingMemberIrrelevantCommand command, CancellationToken cancellationToken)
    {
        MeetingMember? meetingMember = await meetingMemberRepository.GetByIdAsync(command.Id);

        if (meetingMember is null)
        {
            return MeetingMemberErrors.NotFound(command.Id);
        }

        meetingMember.ToggleIrrelevantFlag();

        await meetingMemberRepository.UpdateAsync(meetingMember);

        return Unit.Value;
    }
}
