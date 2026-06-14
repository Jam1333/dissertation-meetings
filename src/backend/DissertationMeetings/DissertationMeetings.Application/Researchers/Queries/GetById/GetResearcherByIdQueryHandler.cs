using DissertationMeetings.Application.Researchers.Mappings;
using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Queries.GetById;

internal sealed class GetResearcherByIdQueryHandler(
    IResearcherRepository researcherRepository) : IQueryHandler<GetResearcherByIdQuery, Result<ResearcherResponse>>
{
    public async ValueTask<Result<ResearcherResponse>> Handle(GetResearcherByIdQuery query, CancellationToken cancellationToken)
    {
        Researcher? researcher = await researcherRepository.GetByIdAsync(
            query.Id, 
            query.IncludeVoiceSample);

        if (researcher is null)
        {
            return ResearcherErrors.NotFound(query.Id);
        }

        return researcher.MapToResponse();
    }
}
