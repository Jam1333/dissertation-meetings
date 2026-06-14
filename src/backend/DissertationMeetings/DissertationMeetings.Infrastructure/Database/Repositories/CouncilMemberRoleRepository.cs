using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class CouncilMemberRoleRepository(
    AppDataConnection dataConnection) : ICouncilMemberRoleRepository
{
    public Task CreateAsync(CouncilMemberRole councilMemberRole)
    {
        return dataConnection.InsertAsync(councilMemberRole);
    }

    public Task DeleteAsync(CouncilMemberRole councilMemberRole)
    {
        return dataConnection.DeleteAsync(councilMemberRole);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.CouncilMemberRoles.AnyAsync(cmr => cmr.Id == id);
    }

    public Task<List<CouncilMemberRole>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilMemberRole> councilMemberRoles = dataConnection.CouncilMemberRoles;

        if (searchTerm is not null)
        {
            councilMemberRoles = councilMemberRoles.Where(cmr => cmr.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            councilMemberRoles = councilMemberRoles.Where(cmr => !cmr.Irrelevant);
        }

        return councilMemberRoles
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<CouncilMemberRole?> GetByIdAsync(Guid id)
    {
        return dataConnection.CouncilMemberRoles.SingleOrDefaultAsync(cmr => cmr.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilMemberRole> councilMemberRoles = dataConnection.CouncilMemberRoles;

        if (searchTerm is not null)
        {
            councilMemberRoles = councilMemberRoles.Where(cmr => cmr.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            councilMemberRoles = councilMemberRoles.Where(cmr => !cmr.Irrelevant);
        }

        return councilMemberRoles.CountAsync();
    }

    public Task UpdateAsync(CouncilMemberRole councilMemberRole)
    {
        return dataConnection.UpdateAsync(councilMemberRole);
    }
}
