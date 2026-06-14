using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Delete;

internal sealed class DeleteMeetingMemberCommandHandler(
    IMeetingMemberRepository meetingMemberRepository) : ICommandHandler<DeleteMeetingMemberCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteMeetingMemberCommand command, CancellationToken cancellationToken)
    {
        MeetingMember? meetingMember = await meetingMemberRepository.GetByIdAsync(command.Id);

        if (meetingMember is null)
        {
            return MeetingMemberErrors.NotFound(command.Id);
        }

        await meetingMemberRepository.DeleteAsync(meetingMember);

        return Unit.Value;
    }
}
