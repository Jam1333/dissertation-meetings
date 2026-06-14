using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceFields.Mappings;
using DissertationMeetings.Application.ScienceFields.Models;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Queries.GetAll;

internal sealed class GetAllScienceFieldsQueryHandler(
    IScienceFieldRepository scienceFieldRepository) : IQueryHandler<GetAllScienceFieldsQuery, PagedList<ScienceFieldResponse>>
{
    public async ValueTask<PagedList<ScienceFieldResponse>> Handle(GetAllScienceFieldsQuery query, CancellationToken cancellationToken)
    {
        List<ScienceField> scienceFields = await scienceFieldRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm, 
            query.IncludeScientificSpecialitiesGroups,
            query.IgnoreIrrelevant);

        int totalCount = await scienceFieldRepository.GetCountAsync(query.SearchTerm, query.IgnoreIrrelevant);

        return PagedList<ScienceFieldResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            scienceFields.Select(sf => sf.MapToResponse()));
    }
}
