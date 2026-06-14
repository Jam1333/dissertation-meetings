using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class SpecialityScienceBranchRepository(
    AppDataConnection dataConnection) : ISpecialityScienceBranchRepository
{
    public Task CreateAsync(SpecialityScienceBranch specialityScienceBranch)
    {
        return dataConnection.InsertAsync(specialityScienceBranch);
    }

    public Task DeleteAsync(SpecialityScienceBranch specialityScienceBranch)
    {
        return dataConnection.DeleteAsync(specialityScienceBranch);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.SpecialityScienceBranches.AnyAsync(ssb => ssb.Id == id);
    }

    public Task<List<SpecialityScienceBranch>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? scientificSpecialityId = null,
        Guid? scienceBranchId = null,
        bool includeEntities = false, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<SpecialityScienceBranch> specialityScienceBranches = dataConnection.SpecialityScienceBranches;

        if (scientificSpecialityId is not null)
        {
            specialityScienceBranches = specialityScienceBranches.Where(ssb => ssb.ScientificSpecialityId == scientificSpecialityId);
        }

        if (scienceBranchId is not null)
        {
            specialityScienceBranches = specialityScienceBranches.Where(ssb => ssb.ScienceBranchId == scienceBranchId);
        }

        if (includeEntities)
        {
            specialityScienceBranches = specialityScienceBranches
                .LoadWith(ssb => ssb.ScientificSpeciality)
                .LoadWith(ssb => ssb.ScienceBranch);
        }

        if (ignoreIrrelevant)
        {
            specialityScienceBranches = specialityScienceBranches.Where(ssb => !ssb.Irrelevant);
        }

        return specialityScienceBranches
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<SpecialityScienceBranch?> GetByIdAsync(Guid id, bool includeEntities)
    {
        IQueryable<SpecialityScienceBranch> specialityScienceBranches = dataConnection.SpecialityScienceBranches;

        if (includeEntities)
        {
            specialityScienceBranches = specialityScienceBranches
                .LoadWith(ssb => ssb.ScientificSpeciality)
                .LoadWith(ssb => ssb.ScienceBranch);
        }

        return specialityScienceBranches.SingleOrDefaultAsync(ssb => ssb.Id == id);
    }

    public Task<int> GetCountAsync(
        Guid? scientificSpecialityId = null,
        Guid? scienceBranchId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<SpecialityScienceBranch> specialityScienceBranches = dataConnection.SpecialityScienceBranches;

        if (ignoreIrrelevant)
        {
            specialityScienceBranches = specialityScienceBranches.Where(ssb => !ssb.Irrelevant);
        }

        return specialityScienceBranches.CountAsync();
    }

    public Task UpdateAsync(SpecialityScienceBranch specialityScienceBranch)
    {
        return dataConnection.UpdateAsync(specialityScienceBranch);
    }
}
