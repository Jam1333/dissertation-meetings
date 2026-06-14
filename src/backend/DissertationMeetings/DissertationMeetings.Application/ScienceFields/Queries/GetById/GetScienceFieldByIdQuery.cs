using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Queries.GetById;

public record GetScienceFieldByIdQuery(
    Guid Id, 
    bool IncludeScientificSpecialitiesGroups) : IQuery<Result<ScienceField>>;
