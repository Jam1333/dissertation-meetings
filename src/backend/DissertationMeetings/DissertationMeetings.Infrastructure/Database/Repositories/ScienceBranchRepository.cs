using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ScienceBranchRepository(
    AppDataConnection dataConnection) : IScienceBranchRepository
{
    public Task CreateAsync(ScienceBranch scienceBranch)
    {
        return dataConnection.InsertAsync(scienceBranch);
    }

    public Task DeleteAsync(ScienceBranch scienceBranch)
    {
        return dataConnection.DeleteAsync(scienceBranch);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ScienceBranches.AnyAsync(sb => sb.Id == id);
    }

    public Task<List<ScienceBranch>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScienceBranch> scienceBranches = dataConnection.ScienceBranches;

        if (searchTerm is not null)
        {
            scienceBranches = scienceBranches.Where(sb => sb.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            scienceBranches = scienceBranches.Where(sb => !sb.Irrelevant);
        }

        return scienceBranches
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<ScienceBranch?> GetByIdAsync(Guid id)
    {
        return dataConnection.ScienceBranches.SingleOrDefaultAsync(sb => sb.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm, bool ignoreIrrelevant = false)
    {
        IQueryable<ScienceBranch> scienceBranches = dataConnection.ScienceBranches;

        if (searchTerm is not null)
        {
            scienceBranches = scienceBranches.Where(sb => sb.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            scienceBranches = scienceBranches.Where(sb => !sb.Irrelevant);
        }

        return scienceBranches.CountAsync();
    }

    public Task UpdateAsync(ScienceBranch scienceBranch)
    {
        return dataConnection.UpdateAsync(scienceBranch);
    }
}
