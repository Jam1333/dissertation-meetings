using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Domain.Entities.ScienceBranches;

namespace DissertationMeetings.Application.ScienceBranches.Mappings;

internal static class ScienceBranchMappingExtensions
{
    public static ScienceBranchResponse MapToResponse(this ScienceBranch scienceBranch)
    {
        return new ScienceBranchResponse(
            scienceBranch.Id,
            scienceBranch.Name,
            scienceBranch.CreatedOnUtc,
            scienceBranch.Irrelevant);
    }
}
