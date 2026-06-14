namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public interface IDissertationMeetingDocumentRepository
{
    Task CreateAsync(DissertationMeetingDocument dissertationMeetingDocument);
    Task<List<DissertationMeetingDocument>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? disserationMeetingId = null,
        bool includeFileContent = false, 
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        Guid? disserationMeetingId = null,
        bool ignoreIrrelevant = false);
    Task<DissertationMeetingDocument?> GetByIdAsync(Guid id, bool includeFileContent = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(DissertationMeetingDocument dissertationMeetingDocument);
    Task DeleteAsync(DissertationMeetingDocument dissertationMeetingDocument);
}
