using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ExpertVoiceSamples.Mappings;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetAll;

internal sealed class GetAllExpertVoiceSamplesQueryHandler(
    IExpertVoiceSampleRepository expertVoiceSampleRepository) : IQueryHandler<GetAllExpertVoiceSamplesQuery, PagedList<ExpertVoiceSampleResponse>>
{
    public async ValueTask<PagedList<ExpertVoiceSampleResponse>> Handle(GetAllExpertVoiceSamplesQuery query, CancellationToken cancellationToken)
    {
        List<ExpertVoiceSample> expertVoiceSamples = await expertVoiceSampleRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.ExpertId,
            query.IgnoreIrrelevant);

        int totalCount = await expertVoiceSampleRepository.GetCountAsync(
            query.ExpertId,
            query.IgnoreIrrelevant);

        var expertVoiceSamplesList = PagedList<ExpertVoiceSampleResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            expertVoiceSamples.Select(evs => evs.MapToResponse()));

        return expertVoiceSamplesList;
    }
}
