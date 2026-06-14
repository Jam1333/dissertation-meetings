namespace DissertationMeetings.Domain.Entities.ScientificSpecialities;

public interface IScientificSpecialityRepository
{
    Task CreateAsync(ScientificSpeciality scientificSpeciality);
    Task<List<ScientificSpeciality>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? scientificSpecialitiesGroupId = null,
        bool includeSpecialityScienceBranches = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(string? searchTerm, Guid? scientificSpecialitiesGroupId = null, bool ignoreIrrelevant = false);
    Task<ScientificSpeciality?> GetByIdAsync(Guid id, bool includeSpecialityScienceBranches = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<bool> ExistsByCipherAsync(string cipher);
    Task UpdateAsync(ScientificSpeciality scientificSpeciality);
    Task DeleteAsync(ScientificSpeciality scientificSpeciality);
}
