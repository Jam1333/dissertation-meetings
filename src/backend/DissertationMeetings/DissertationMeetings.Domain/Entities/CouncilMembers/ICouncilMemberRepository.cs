namespace DissertationMeetings.Domain.Entities.CouncilMembers;

public interface ICouncilMemberRepository
{
    Task CreateAsync(CouncilMember councilMember);
    Task<List<CouncilMember>> GetAllAsync(
        int page,
        int pageSize,
        Guid? councilId = null,
        Guid? expertId = null,
        Guid? councilMemberRoleId = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        Guid? councilId = null, 
        Guid? expertId = null,
        Guid? councilMemberRoleId = null,
        bool ignoreIrrelevant = false);
    Task<CouncilMember?> GetByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(CouncilMember councilMember);
    Task DeleteAsync(CouncilMember councilMember);
}
