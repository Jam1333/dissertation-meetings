namespace DissertationMeetings.Domain.Entities.MeetingMemberRoles;

public interface IMeetingMemberRoleRepository
{
    Task CreateAsync(MeetingMemberRole meetingMemberRole);
    Task<List<MeetingMemberRole>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false);
    Task<MeetingMemberRole?> GetByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(MeetingMemberRole meetingMemberRole);
    Task DeleteAsync(MeetingMemberRole meetingMemberRole);
}
