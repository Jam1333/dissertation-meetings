using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Queries.GetAll;

public record GetAllCouncilSpecialitiesQuery(
    int Page, 
    int PageSize, 
    Guid? CouncilId, 
    Guid? SpecialityScienceBranchId,
    bool IgnoreIrrelevant) : IQuery<PagedList<CouncilSpecialityResponse>>;
