namespace DissertationMeetings.Domain.Entities.CouncilSpecialities;

public interface ICouncilSpecialityRepository
{
    Task CreateAsync(CouncilSpeciality councilSpeciality);
    Task<List<CouncilSpeciality>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? specialityScienceBranchId = null, 
        Guid? councilId = null, 
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? specialityScienceBranchId = null,
        Guid? councilId = null,
        bool ignoreIrrelevant = false);
    Task<CouncilSpeciality?> GetByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(CouncilSpeciality councilSpeciality);
    Task DeleteAsync(CouncilSpeciality councilSpeciality);
}
