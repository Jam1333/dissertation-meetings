using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetAll;

public record GetAllSpecialityScienceBranchesQuery(
    int Page, 
    int PageSize, 
    Guid? ScientificSpecialityId,
    Guid? ScienceBranchId,
    bool IncludeEntities,
    bool IgnoreIrrelevant) : IQuery<PagedList<SpecialityScienceBranchResponse>>;
