namespace DissertationMeetings.Domain.Entities.Researchers;

public interface IResearcherVoiceSampleRepository
{
    Task CreateAsync(ResearcherVoiceSample researcherVoiceSample);
    Task<List<ResearcherVoiceSample>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? researcherId = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? researcherId = null, 
        bool ignoreIrrelevant = false);
    Task<ResearcherVoiceSample?> GetByIdAsync(Guid id);
    Task<ResearcherVoiceSample?> GetByResearcherIdAsync(Guid researcherId);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(ResearcherVoiceSample researcherVoiceSample);
    Task DeleteAsync(Guid id);
}
