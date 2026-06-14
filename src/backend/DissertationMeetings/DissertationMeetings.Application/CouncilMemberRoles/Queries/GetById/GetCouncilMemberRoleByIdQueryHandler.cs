using DissertationMeetings.Application.CouncilMemberRoles.Mappings;
using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Queries.GetById;

internal sealed class GetCouncilMemberRoleByIdQueryHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : IQueryHandler<GetCouncilMemberRoleByIdQuery, Result<CouncilMemberRoleResponse>>
{
    public async ValueTask<Result<CouncilMemberRoleResponse>> Handle(GetCouncilMemberRoleByIdQuery query, CancellationToken cancellationToken)
    {
        CouncilMemberRole? councilMemberRole = await councilMemberRoleRepository.GetByIdAsync(query.Id);

        if (councilMemberRole is null)
        {
            return CouncilMemberRoleErrors.NotFound(query.Id);
        }

        return councilMemberRole.MapToResponse();
    }
}
