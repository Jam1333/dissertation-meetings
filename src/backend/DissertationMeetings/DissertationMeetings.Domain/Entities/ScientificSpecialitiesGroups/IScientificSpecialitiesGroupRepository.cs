namespace DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;

public interface IScientificSpecialitiesGroupRepository
{
    Task CreateAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup);
    Task<List<ScientificSpecialitiesGroup>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? scienceFieldId= null,
        bool includeScientificSpecialities = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(string? searchTerm, Guid? scienceFieldId = null, bool ignoreIrrelevant = false);
    Task<ScientificSpecialitiesGroup?> GetByIdAsync(Guid id, bool includeScientificSpecialities = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<bool> ExistsByCipherAsync(string cipher);
    Task UpdateAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup);
    Task DeleteAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup);
}
