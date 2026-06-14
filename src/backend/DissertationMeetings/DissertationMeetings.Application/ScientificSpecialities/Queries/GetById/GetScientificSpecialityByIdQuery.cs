using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Queries.GetById;

public record GetScientificSpecialityByIdQuery(
    Guid Id, 
    bool IncludeSpecialityScienceBranches) : IQuery<Result<ScientificSpecialityResponse>>;
