namespace DissertationMeetings.Domain.Entities.Experts;

public interface IExpertVoiceSampleRepository
{
    Task CreateAsync(ExpertVoiceSample expertVoiceSample);
    Task<List<ExpertVoiceSample>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? expertId = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? expertId = null, 
        bool ignoreIrrelevant = false);
    Task<ExpertVoiceSample?> GetByIdAsync(Guid id);
    Task<ExpertVoiceSample?> GetByIdExpertIdAsync(Guid expertId);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(ExpertVoiceSample expertVoiceSample);
    Task DeleteAsync(Guid id);
}
