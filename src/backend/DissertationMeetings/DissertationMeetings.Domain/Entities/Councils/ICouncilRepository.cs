namespace DissertationMeetings.Domain.Entities.Councils;

public interface ICouncilRepository
{
    Task CreateAsync(Council council);
    Task<List<Council>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false);
    Task<Council?> GetByIdAsync(Guid id, bool includeMembers = false, bool includeSpecialities = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<bool> ExistsByCipherAsync(string cipher);
    Task UpdateAsync(Council council);
    Task DeleteAsync(Council council);
}
