using DissertationMeetings.Application.CouncilSpecialities.Mappings;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Queries.GetById;

internal sealed class GetCouncilSpecialityByIdQueryHandler(
    ICouncilSpecialityRepository councilSpecialityRepository) : IQueryHandler<GetCouncilSpecialityByIdQuery, Result<CouncilSpecialityResponse>>
{
    public async ValueTask<Result<CouncilSpecialityResponse>> Handle(GetCouncilSpecialityByIdQuery query, CancellationToken cancellationToken)
    {
        CouncilSpeciality? councilSpeciality = await councilSpecialityRepository.GetByIdAsync(query.Id);

        if (councilSpeciality is null)
        {
            return CouncilSpecialityErrors.NotFound(query.Id);
        }

        return councilSpeciality.MapToResponse();
    }
}
