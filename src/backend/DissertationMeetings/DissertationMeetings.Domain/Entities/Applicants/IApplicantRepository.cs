using DissertationMeetings.Domain.Entities.Aspirants;

namespace DissertationMeetings.Domain.Entities.Applicants;

public interface IApplicantRepository
{
    Task CreateAsync(Applicant applicant);
    Task<List<Applicant>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        Guid? researcherId = null,
        bool includeApplicantDocuments = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        Guid? researcherId = null,
        bool ignoreIrrelevant = false);
    Task<Applicant?> GetByIdAsync(
        Guid id, 
        bool includeApplicantDocuments = false,
        bool includeVoiceSamples = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(Applicant applicant);
    Task DeleteAsync(Applicant applicant);
}
