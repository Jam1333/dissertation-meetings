namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public interface IDissertationMeetingRepository
{
    Task CreateAsync(DissertationMeeting dissertationMeeting);
    Task<List<DissertationMeeting>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? applicantId = null, 
        Guid? councilSpecialityId = null,
        Guid? councilId = null,
        bool includeMembers = false,
        DateTime? startDateTime = null,
        DateTime? endDateTime = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        Guid? applicantId = null,
        Guid? councilSpecialityId = null,
        Guid? councilId = null,
        DateTime? startDateTime = null,
        DateTime? endDateTime = null,
        bool ignoreIrrelevant = false);
    Task<DissertationMeeting?> GetByIdAsync(
        Guid id,
        bool includeMembers = false,
        bool includeDocuments = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(DissertationMeeting dissertationMeeting);
    Task DeleteAsync(DissertationMeeting dissertationMeeting);
}
