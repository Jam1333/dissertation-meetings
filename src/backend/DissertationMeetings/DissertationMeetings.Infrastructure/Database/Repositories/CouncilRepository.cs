using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class CouncilRepository(
    AppDataConnection dataConnection) : ICouncilRepository
{
    public Task CreateAsync(Council council)
    {
        return dataConnection.InsertAsync(council);
    }

    public Task DeleteAsync(Council council)
    {
        return dataConnection.DeleteAsync(council);
    }

    public Task<bool> ExistsByCipherAsync(string cipher)
    {
        return dataConnection.Councils.AnyAsync(c => c.Cipher == cipher);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.Councils.AnyAsync(c => c.Id == id);
    }

    public Task<List<Council>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<Council> councils = dataConnection.Councils;

        if (searchTerm is not null)
        {
            councils = councils.Where(c => c.Cipher.Contains(searchTerm) || c.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            councils = councils.Where(c => !c.Irrelevant);
        }

        return councils
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public async Task<Council?> GetByIdAsync(Guid id, bool includeMembers = false, bool includeSpecialities = false)
    {
        Council? council = await dataConnection.Councils.SingleOrDefaultAsync(c => c.Id == id);

        if (council is null)
        {
            return council;
        }

        if (includeMembers)
        {
            council.CouncilMembers = await dataConnection.CouncilMembers
                .Where(cm => cm.CouncilId == id)
                .LoadWith(cm => cm.Expert)
                .LoadWith(cm => cm.CouncilMemberRole)
                .ToArrayAsync();
        }

        if (includeSpecialities)
        {
            council.CouncilSpecialities = await dataConnection.CouncilSpecialities
                .Where(cs => cs.CouncilId == id)
                .LoadWith(cs => cs.SpecialityScienceBranch)
                .ThenLoad(ssb => ssb.ScienceBranch)
                .LoadWith(cs => cs.SpecialityScienceBranch)
                .ThenLoad(ssb => ssb.ScientificSpeciality)
                .ToArrayAsync();
        }

        return council;
    }

    public Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false)
    {
        IQueryable<Council> councils = dataConnection.Councils;

        if (searchTerm is not null)
        {
            councils = councils.Where(c => c.Cipher.Contains(searchTerm) || c.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            councils = councils.Where(c => !c.Irrelevant);
        }

        return councils.CountAsync();
    }

    public Task UpdateAsync(Council council)
    {
        return dataConnection.UpdateAsync(council);
    }
}
