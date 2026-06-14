using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Queries.GetById;

public record GetScienceBranchByIdQuery(
    Guid Id) : IQuery<Result<ScienceBranchResponse>>;
