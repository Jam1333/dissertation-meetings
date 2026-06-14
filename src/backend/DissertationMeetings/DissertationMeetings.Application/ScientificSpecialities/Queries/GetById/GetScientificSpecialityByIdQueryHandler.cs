using DissertationMeetings.Application.ScientificSpecialities.Mappings;
using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Queries.GetById;

internal sealed class GetScientificSpecialityByIdQueryHandler(
    IScientificSpecialityRepository scientificSpecialityRepository) : IQueryHandler<GetScientificSpecialityByIdQuery, Result<ScientificSpecialityResponse>>
{
    public async ValueTask<Result<ScientificSpecialityResponse>> Handle(GetScientificSpecialityByIdQuery query, CancellationToken cancellationToken)
    {
        ScientificSpeciality? scientificSpeciality = await scientificSpecialityRepository.GetByIdAsync(
            query.Id, 
            query.IncludeSpecialityScienceBranches);

        if (scientificSpeciality is null)
        {
            return ScientificSpecialityErrors.NotFound(query.Id);
        }

        return scientificSpeciality.MapToResponse();
    }
}
