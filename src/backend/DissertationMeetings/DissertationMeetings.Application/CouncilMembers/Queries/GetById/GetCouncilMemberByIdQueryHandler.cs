using DissertationMeetings.Application.CouncilMembers.Mappings;
using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Queries.GetById;

internal sealed class GetCouncilMemberByIdQueryHandler(
    ICouncilMemberRepository councilMemberRepository) : IQueryHandler<GetCouncilMemberByIdQuery, Result<CouncilMemberResponse>>
{
    public async ValueTask<Result<CouncilMemberResponse>> Handle(GetCouncilMemberByIdQuery query, CancellationToken cancellationToken)
    {
        CouncilMember? councilMember = await councilMemberRepository.GetByIdAsync(query.Id);

        if (councilMember is null)
        {
            return CouncilMemberErrors.NotFound(query.Id);
        }

        return councilMember.MapToResponse();
    }
}
