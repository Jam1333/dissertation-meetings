namespace DissertationMeetings.Domain.Entities.ScienceFields;

public interface IScienceFieldRepository
{
    Task CreateAsync(ScienceField scienceField);
    Task<List<ScienceField>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool includeScientificSpecialityGroups = false,
        bool ignoreIrrelevant = false);
    Task<ScienceField?> GetByIdAsync(Guid id, bool includeScientificSpecialityGroups = false);
    Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<bool> ExistsByCipherAsync(string cipher);
    Task UpdateAsync(ScienceField scienceField);
    Task DeleteAsync(ScienceField scienceField);
}
