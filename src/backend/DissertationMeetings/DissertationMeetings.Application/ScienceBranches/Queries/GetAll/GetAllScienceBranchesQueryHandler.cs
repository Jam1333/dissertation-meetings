using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceBranches.Mappings;
using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Queries.GetAll;

internal sealed class GetAllScienceBranchesQueryHandler(
    IScienceBranchRepository scienceBranchRepository) : IQueryHandler<GetAllScienceBranchesQuery, PagedList<ScienceBranchResponse>>
{
    public async ValueTask<PagedList<ScienceBranchResponse>> Handle(GetAllScienceBranchesQuery query, CancellationToken cancellationToken)
    {
        List<ScienceBranch> scienceBranches = await scienceBranchRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm,
            query.IgnoreIrrelevant);

        int totalCount = await scienceBranchRepository.GetCountAsync(query.SearchTerm, query.IgnoreIrrelevant);

        var scienceBranchesList = PagedList<ScienceBranchResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            scienceBranches.Select(sb => sb.MapToResponse()));

        return scienceBranchesList;
    }
}
