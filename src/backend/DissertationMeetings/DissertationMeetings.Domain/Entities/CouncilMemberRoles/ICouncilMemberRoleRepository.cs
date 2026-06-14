namespace DissertationMeetings.Domain.Entities.CouncilMemberRoles;

public interface ICouncilMemberRoleRepository
{
    Task CreateAsync(CouncilMemberRole councilMemberRole);
    Task<List<CouncilMemberRole>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false);
    Task<CouncilMemberRole?> GetByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task UpdateAsync(CouncilMemberRole councilMemberRole);
    Task DeleteAsync(CouncilMemberRole councilMemberRole);
}
