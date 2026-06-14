using DissertationMeetings.Application.Experts.Mappings;
using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Queries.GetById;

internal sealed class GetExpertByIdQueryHandler(
    IExpertRepository expertRepository) : IQueryHandler<GetExpertByIdQuery, Result<ExpertResponse>>
{
    public async ValueTask<Result<ExpertResponse>> Handle(GetExpertByIdQuery query, CancellationToken cancellationToken)
    {
        Expert? expert = await expertRepository.GetByIdAsync(
            query.Id, 
            query.IncludeVoiceSample);

        if (expert is null)
        {
            return ExpertErrors.NotFound(query.Id);
        }

        return expert.MapToResponse();
    }
}
