using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.SpecialityScienceBranches.Mappings;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetAll;

internal sealed class GetAllSpecialityScienceBranchesQueryHandler(
    ISpecialityScienceBranchRepository specialityScienceBranchRepository) : IQueryHandler<GetAllSpecialityScienceBranchesQuery, PagedList<SpecialityScienceBranchResponse>>
{
    public async ValueTask<PagedList<SpecialityScienceBranchResponse>> Handle(GetAllSpecialityScienceBranchesQuery query, CancellationToken cancellationToken)
    {
        List<SpecialityScienceBranch> specialityScienceBranches = await specialityScienceBranchRepository.GetAllAsync(
            query.Page, 
            query.PageSize,
            query.ScientificSpecialityId,
            query.ScienceBranchId,
            query.IncludeEntities,
            query.IgnoreIrrelevant);

        int count = await specialityScienceBranchRepository.GetCountAsync(
            query.ScientificSpecialityId,
            query.ScienceBranchId,
            query.IgnoreIrrelevant);

        var specialityScienceBranchesList = PagedList<SpecialityScienceBranchResponse>.Create(
            query.Page,
            query.PageSize,
            count,
            specialityScienceBranches.Select(ssb => ssb.MapToResponse()));

        return specialityScienceBranchesList;
    }
}
