namespace DissertationMeetings.Domain.Entities.Applicants;

public interface IApplicantDocumentRepository
{
    Task CreateAsync(ApplicantDocument applicantDocument);
    Task<List<ApplicantDocument>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        Guid? applicantId = null,
        bool includeFileContent = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null, 
        Guid? applicantId = null, bool 
        ignoreIrrelevant = false);
    Task<ApplicantDocument?> GetByIdAsync(Guid id, bool includeFileContent = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(ApplicantDocument applicantDocument);
    Task DeleteAsync(ApplicantDocument applicantDocument);
}
