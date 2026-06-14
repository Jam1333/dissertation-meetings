namespace DissertationMeetings.Domain.Entities.Experts;

public interface IExpertRepository
{
    Task CreateAsync(Expert expert);
    Task<List<Expert>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        bool ignoreIrrelevant = false);
    Task<Expert?> GetByIdAsync(Guid id, bool includeVoiceSample = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(Expert expert);
    Task DeleteAsync(Expert expert);
}
