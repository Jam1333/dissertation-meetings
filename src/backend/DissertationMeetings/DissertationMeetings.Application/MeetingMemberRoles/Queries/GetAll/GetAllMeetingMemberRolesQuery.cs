using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Queries.GetAll;

public record GetAllMeetingMemberRolesQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    bool IgnoreIrrelevant) : IQuery<PagedList<MeetingMemberRoleResponse>>;
