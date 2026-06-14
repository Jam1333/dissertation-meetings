namespace DissertationMeetings.Domain.Entities.Researchers;

public interface IResearcherRepository
{
    Task CreateAsync(Researcher researcher);
    Task<List<Researcher>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        bool ignoreIrrelevant = false);
    Task<Researcher?> GetByIdAsync(Guid id, bool includeVoiceSample = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(Researcher researcher);
    Task DeleteAsync(Researcher researcher);
}
