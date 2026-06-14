using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMemberRoles.Models;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Queries.GetAll;

public record GetAllCouncilMemberRolesQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    bool IgnoreIrrelevant) : IQuery<PagedList<CouncilMemberRoleResponse>>;
