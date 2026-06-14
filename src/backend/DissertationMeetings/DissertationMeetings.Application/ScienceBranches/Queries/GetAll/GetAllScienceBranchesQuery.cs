using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceBranches.Models;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Queries.GetAll;

public record GetAllScienceBranchesQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm,
    bool IgnoreIrrelevant) : IQuery<PagedList<ScienceBranchResponse>>;
