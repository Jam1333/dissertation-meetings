using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetings.Models;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetAll;

public record GetAllDissertationMeetingsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm,
    Guid? ApplicantId,
    Guid? CouncilSpecialityId,
    Guid? CouncilId,
    bool IncludeMembers,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    bool IgnoreIrrelevant) : IQuery<PagedList<DissertationMeetingResponse>>;
