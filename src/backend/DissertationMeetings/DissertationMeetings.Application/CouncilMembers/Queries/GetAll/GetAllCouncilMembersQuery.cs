using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMembers.Models;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Queries.GetAll;

public record GetAllCouncilMembersQuery(
    int Page, 
    int PageSize, 
    Guid? ExpertId, 
    Guid? CouncilId, 
    Guid? CouncilMemberRoleId, 
    bool IgnoreIrrelevant) : IQuery<PagedList<CouncilMemberResponse>>;
