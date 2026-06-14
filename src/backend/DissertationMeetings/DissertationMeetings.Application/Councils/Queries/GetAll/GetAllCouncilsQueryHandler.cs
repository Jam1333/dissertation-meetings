using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Councils.Mappings;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetAll;

internal sealed class GetAllCouncilsQueryHandler(
    ICouncilRepository councilRespository) : IQueryHandler<GetAllCouncilsQuery, PagedList<CouncilResponse>>
{
    public async ValueTask<PagedList<CouncilResponse>> Handle(GetAllCouncilsQuery query, CancellationToken cancellationToken)
    {
        List<Council> councils = await councilRespository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm,
            query.IgnoreIrrelevant);

        int totalCount = await councilRespository.GetCountAsync(query.SearchTerm, query.IgnoreIrrelevant);

        var councilsList = PagedList<CouncilResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            councils.Select(c => c.MapToResponse()));

        return councilsList;
    }
}
