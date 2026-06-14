using DissertationMeetings.Application.ExpertVoiceSamples.Mappings;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetById;

internal sealed class GetExpertVoiceSampleByIdQueryHandler(
    IExpertVoiceSampleRepository expertVoiceSampleRepository) : IQueryHandler<GetExpertVoiceSampleByIdQuery, Result<ExpertVoiceSampleResponse>>
{
    public async ValueTask<Result<ExpertVoiceSampleResponse>> Handle(GetExpertVoiceSampleByIdQuery query, CancellationToken cancellationToken)
    {
        ExpertVoiceSample? expertVoiceSample = await expertVoiceSampleRepository.GetByIdAsync(query.Id);

        if (expertVoiceSample is null)
        {
            return ExpertVoiceSampleErrors.NotFound(query.Id);
        }

        return expertVoiceSample.MapToResponse();
    }
}
