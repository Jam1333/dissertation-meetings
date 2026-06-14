using DissertationMeetings.Application.Councils.Mappings;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetById;

internal sealed class GetCouncilByIdQueryHandler(
    ICouncilRepository councilRespository) : IQueryHandler<GetCouncilByIdQuery, Result<CouncilResponse>>
{
    public async ValueTask<Result<CouncilResponse>> Handle(GetCouncilByIdQuery query, CancellationToken cancellationToken)
    {
        Council? council = await councilRespository.GetByIdAsync(
            query.Id, 
            query.IncludeMembers, 
            query.IncludeSpecialities);

        if (council is null)
        {
            return CouncilErrors.NotFound(query.Id);
        }

        return council.MapToResponse();
    }
}
