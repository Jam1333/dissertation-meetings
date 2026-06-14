using DissertationMeetings.Application.DissertationMeetingResults.Mappings;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Queries.GetById;

internal sealed class GetDissertationMeetingResultByIdQueryHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository) : IQueryHandler<GetDissertationMeetingResultByIdQuery, Result<DissertationMeetingResultResponse>>
{
    public async ValueTask<Result<DissertationMeetingResultResponse>> Handle(GetDissertationMeetingResultByIdQuery query, CancellationToken cancellationToken)
    {
        DissertationMeetingResult? dissertationMeetingResult = await dissertationMeetingResultRepository.GetByIdAsync(query.Id);

        if (dissertationMeetingResult is null)
        {
            return DissertationMeetingResultErrors.NotFound(query.Id);
        }

        return dissertationMeetingResult.MapToResponse();
    }
}
