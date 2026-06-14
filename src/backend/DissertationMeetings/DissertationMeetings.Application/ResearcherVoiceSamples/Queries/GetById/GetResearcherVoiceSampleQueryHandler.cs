using DissertationMeetings.Application.ResearcherVoiceSamples.Mappings;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetById;

internal sealed class GetResearcherVoiceSampleQueryHandler(
    IResearcherVoiceSampleRepository researcherVoiceSampleRepository) : IQueryHandler<GetResearcherVoiceSampleByIdQuery, Result<ResearcherVoiceSampleResponse>>
{
    public async ValueTask<Result<ResearcherVoiceSampleResponse>> Handle(GetResearcherVoiceSampleByIdQuery query, CancellationToken cancellationToken)
    {
        ResearcherVoiceSample? researcherVoiceSample = await researcherVoiceSampleRepository.GetByIdAsync(query.Id);

        if (researcherVoiceSample is null)
        {
            return ResearcherVoiceSampleErrors.NotFound(query.Id);
        }

        return researcherVoiceSample.MapToResponse();
    }
}
