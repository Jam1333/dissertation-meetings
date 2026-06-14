namespace DissertationMeetings.Domain.Entities.ScienceBranches;

public interface IScienceBranchRepository
{
    Task CreateAsync(ScienceBranch scienceBranch);
    Task<List<ScienceBranch>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false);
    Task<ScienceBranch?> GetByIdAsync(Guid id);
    Task<int> GetCountAsync(string? searchTerm, bool ignoreIrrelevant = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(ScienceBranch scienceBranch);
    Task DeleteAsync(ScienceBranch scienceBranch);
}
