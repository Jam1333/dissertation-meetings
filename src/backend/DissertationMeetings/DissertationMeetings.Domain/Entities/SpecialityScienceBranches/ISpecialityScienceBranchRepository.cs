namespace DissertationMeetings.Domain.Entities.SpecialityScienceBranches;

public interface ISpecialityScienceBranchRepository
{
    Task CreateAsync(SpecialityScienceBranch specialityScienceBranch);
    Task<List<SpecialityScienceBranch>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? scientificSpecialityId = null,
        Guid? scienceBranchId = null,
        bool includeEntities = false, 
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? scientificSpecialityId = null,
        Guid? scienceBranchId = null,
        bool ignoreIrrelevant = false);
    Task<SpecialityScienceBranch?> GetByIdAsync(Guid id, bool includeEntities = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(SpecialityScienceBranch specialityScienceBranch);
    Task DeleteAsync(SpecialityScienceBranch specialityScienceBranch);
}
