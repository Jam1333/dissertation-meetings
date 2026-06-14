using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Update;

internal sealed class UpdateMeetingMemberCommandHandler(
    IMeetingMemberRepository meetingMemberRepository) : ICommandHandler<UpdateMeetingMemberCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateMeetingMemberCommand command, CancellationToken cancellationToken)
    {
        MeetingMember? meetingMember = await meetingMemberRepository.GetByIdAsync(command.Id);

        if (meetingMember is null)
        {
            return MeetingMemberErrors.NotFound(command.Id);
        }

        meetingMember.UpdateStatus(
            Enum.Parse<PresenceStatus>(command.PresenceStatus),
            Enum.Parse<ParticipationStatus>(command.ParticipationStatus));

        await meetingMemberRepository.UpdateAsync(meetingMember);

        return Unit.Value;
    }
}
