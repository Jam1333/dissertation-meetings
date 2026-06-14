using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Delete;

public record DeleteMeetingMemberCommand(Guid Id) : ICommand<Result<Unit>>;
