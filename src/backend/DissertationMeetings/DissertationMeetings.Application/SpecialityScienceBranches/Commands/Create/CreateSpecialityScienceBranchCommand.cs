using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.Create;

public record CreateSpecialityScienceBranchCommand(
    Guid ScientificSpecialityId, 
    Guid ScienceBranchId) : ICommand<Result<Guid>>;
