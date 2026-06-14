using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Experts.Mappings;
using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;

namespace DissertationMeetings.Application.Experts.Queries.GetAll;

internal sealed class GetAllExpertsQueryHandler(
    IExpertRepository expertRepository) : IQueryHandler<GetAllExpertsQuery, PagedList<ExpertResponse>>
{
    public async ValueTask<PagedList<ExpertResponse>> Handle(GetAllExpertsQuery query, CancellationToken cancellationToken)
    {
        List<Expert> experts = await expertRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm, 
            query.IncludeVoiceSample, 
            query.IgnoreIrrelevant);

        int totalCount = await expertRepository.GetCountAsync(query.SearchTerm, query.IgnoreIrrelevant);

        var expertsList = PagedList<ExpertResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            experts.Select(e => e.MapToResponse()));

        return expertsList;
    }
}
