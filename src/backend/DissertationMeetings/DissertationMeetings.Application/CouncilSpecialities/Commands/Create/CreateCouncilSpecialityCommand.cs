using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Commands.Create;

public record CreateCouncilSpecialityCommand(
    Guid CouncilId,
    Guid SpecialityScienceBranchId) : ICommand<Result<Guid>>;
