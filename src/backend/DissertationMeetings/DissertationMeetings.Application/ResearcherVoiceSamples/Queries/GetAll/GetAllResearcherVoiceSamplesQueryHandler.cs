using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ResearcherVoiceSamples.Mappings;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetAll;

internal sealed class GetAllResearcherVoiceSamplesQueryHandler(
    IResearcherVoiceSampleRepository researcherVoiceSampleRepository) : IQueryHandler<GetAllResearcherVoiceSamplesQuery, PagedList<ResearcherVoiceSampleResponse>>
{
    public async ValueTask<PagedList<ResearcherVoiceSampleResponse>> Handle(GetAllResearcherVoiceSamplesQuery query, CancellationToken cancellationToken)
    {
        List<ResearcherVoiceSample> researcherVoiceSamples = await researcherVoiceSampleRepository.GetAllAsync(
            query.Page, 
            query.PageSize,
            query.ResearcherId,
            query.IgnoreIrrelevant);

        int totalCount = await researcherVoiceSampleRepository.GetCountAsync(
            query.ResearcherId,
            query.IgnoreIrrelevant);

        var researcherVoiceSamplesList = PagedList<ResearcherVoiceSampleResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            researcherVoiceSamples.Select(rvs => rvs.MapToResponse()));

        return researcherVoiceSamplesList;
    }
}
