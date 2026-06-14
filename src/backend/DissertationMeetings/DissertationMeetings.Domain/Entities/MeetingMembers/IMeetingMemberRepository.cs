namespace DissertationMeetings.Domain.Entities.MeetingMembers;

public interface IMeetingMemberRepository
{
    Task CreateAsync(MeetingMember meetingMember);
    Task<List<MeetingMember>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? dissertationMeetingId = null, 
        Guid? councilMemberId = null, 
        Guid? meetingMemberRoleId = null,
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? dissertationMeetingId = null,
        Guid? councilMemberId = null,
        Guid? meetingMemberRoleId = null,
        bool ignoreIrrelevant = false);
    Task<MeetingMember?> GetByIdAsync(Guid id, bool includeVoiceSample = false);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(MeetingMember meetingMember);
    Task DeleteAsync(MeetingMember meetingMember);
}
