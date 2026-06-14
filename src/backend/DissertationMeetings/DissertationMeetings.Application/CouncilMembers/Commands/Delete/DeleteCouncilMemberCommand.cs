using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.Delete;

public record DeleteCouncilMemberCommand(Guid Id) : ICommand<Result<Unit>>;
