using DissertationMeetings.Application.ScientificSpecialitiesGroups.Mappings;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetById;

internal class GetScientificSpecialitiesGroupByIdQueryHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository) 
    : IQueryHandler<GetScientificSpecialitiesGroupByIdQuery, Result<ScientificSpecialitiesGroupResponse>>
{
    public async ValueTask<Result<ScientificSpecialitiesGroupResponse>> Handle(GetScientificSpecialitiesGroupByIdQuery query, CancellationToken cancellationToken)
    {
        ScientificSpecialitiesGroup? scientificSpecialitiesGroup = await scientificSpecialitiesGroupRepository.GetByIdAsync(query.Id);

        if (scientificSpecialitiesGroup is null) 
        {
            return ScientificSpecialitiesGroupErrors.NotFound(query.Id);
        }

        return scientificSpecialitiesGroup.MapToResponse();
    }
}
