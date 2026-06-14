using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.Delete;

public record DeleteCouncilSpecialityCommand(Guid Id) : ICommand<Result<Unit>>;
