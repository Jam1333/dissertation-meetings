using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetById;

public record GetScientificSpecialitiesGroupByIdQuery(
    Guid Id, 
    bool IncludeScientificSpecialities) : IQuery<Result<ScientificSpecialitiesGroupResponse>>;
