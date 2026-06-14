namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public interface IDissertationMeetingResultRepository
{
    Task CreateAsync(DissertationMeetingResult dissertationMeetingResult);
    Task<List<DissertationMeetingResult>> GetAllAsync(
        int page, 
        int pageSize,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(bool ignoreIrrelevant = false);
    Task<DissertationMeetingResult?> GetByIdAsync(Guid id);
    Task<DissertationMeetingResult?> GetByDissertationMeetingIdAsync(Guid dissertationMeetingId);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<bool> ExistsByDissertationMeetingId(Guid dissertationMeetingId);
    Task UpdateAsync(DissertationMeetingResult dissertationMeetingResult);
    Task DeleteAsync(DissertationMeetingResult dissertationMeetingResult);
}
