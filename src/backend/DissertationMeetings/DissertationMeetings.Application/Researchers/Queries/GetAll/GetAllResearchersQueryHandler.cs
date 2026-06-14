using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Researchers.Mappings;
using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Queries.GetAll;

internal sealed class GetAllResearchersQueryHandler(
    IResearcherRepository researcherRepository) : IQueryHandler<GetAllResearchersQuery, PagedList<ResearcherResponse>>
{
    public async ValueTask<PagedList<ResearcherResponse>> Handle(GetAllResearchersQuery query, CancellationToken cancellationToken)
    {
        List<Researcher> researchers = await researcherRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm, 
            query.IncludeVoiceSample,
            query.IgnoreIrrelevant);

        int totalCount = await researcherRepository.GetCountAsync(query.SearchTerm, query.IgnoreIrrelevant);

        var researchersList = PagedList<ResearcherResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            researchers.Select(r => r.MapToResponse()));

        return researchersList;
    }
}
