using DissertationMeetings.Application.ScienceBranches.Mappings;
using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Queries.GetById;

internal sealed class GetScienceBranchByIdQueryHandler(
    IScienceBranchRepository scienceBranchRepository) : IQueryHandler<GetScienceBranchByIdQuery, Result<ScienceBranchResponse>>
{
    public async ValueTask<Result<ScienceBranchResponse>> Handle(GetScienceBranchByIdQuery query, CancellationToken cancellationToken)
    {
        ScienceBranch? scienceBranch = await scienceBranchRepository.GetByIdAsync(query.Id);

        if (scienceBranch is null)
        {
            return ScienceBranchErrors.NotFound(query.Id);
        }

        return scienceBranch.MapToResponse();
    }
}
