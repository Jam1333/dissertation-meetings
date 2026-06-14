using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.ToggleIrrelevant;

public record ToggleMeetingMemberIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
