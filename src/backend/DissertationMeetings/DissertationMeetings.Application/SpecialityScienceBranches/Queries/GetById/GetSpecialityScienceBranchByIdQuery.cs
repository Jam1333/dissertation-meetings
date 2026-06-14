using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetById;

public record GetSpecialityScienceBranchByIdQuery(
    Guid Id, 
    bool IncludeEntities) : IQuery<Result<SpecialityScienceBranchResponse>>;
