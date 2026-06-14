using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMembers.Models;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Queries.GetAll;

public record GetAllMeetingMembersQuery(
    int Page, 
    int PageSize, 
    Guid? DissertationMeetingId, 
    Guid? CouncilMemberId, 
    Guid? MeetingMemberRoleId, 
    bool IgnoreIrrelevant) : IQuery<PagedList<MeetingMemberResponse>>;
