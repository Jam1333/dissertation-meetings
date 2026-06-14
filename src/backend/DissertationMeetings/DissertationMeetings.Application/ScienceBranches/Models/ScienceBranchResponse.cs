namespace DissertationMeetings.Application.ScienceBranches.Models;

public record ScienceBranchResponse(
    Guid Id,
    string Name,
    DateTime CreatedOnUtc,
    bool Irrelevant);
