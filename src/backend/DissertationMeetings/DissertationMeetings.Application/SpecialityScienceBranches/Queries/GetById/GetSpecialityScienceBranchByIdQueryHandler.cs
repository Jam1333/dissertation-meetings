using DissertationMeetings.Application.SpecialityScienceBranches.Mappings;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetById;

internal sealed class GetSpecialityScienceBranchByIdQueryHandler(
    ISpecialityScienceBranchRepository specialityScienceBranchRepository) : IQueryHandler<GetSpecialityScienceBranchByIdQuery, Result<SpecialityScienceBranchResponse>>
{
    public async ValueTask<Result<SpecialityScienceBranchResponse>> Handle(GetSpecialityScienceBranchByIdQuery query, CancellationToken cancellationToken)
    {
        SpecialityScienceBranch? specialityScienceBranch = await specialityScienceBranchRepository.GetByIdAsync(
            query.Id, 
            query.IncludeEntities);

        if (specialityScienceBranch is null)
        {
            return SpecialityScienceBranchErrors.NotFound(query.Id);
        }

        return specialityScienceBranch.MapToResponse();
    }
}
