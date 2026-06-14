using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class CouncilSpecialityRepository(
    AppDataConnection dataConnection) : ICouncilSpecialityRepository
{
    public Task CreateAsync(CouncilSpeciality councilSpeciality)
    {
        return dataConnection.InsertAsync(councilSpeciality);
    }

    public Task DeleteAsync(CouncilSpeciality councilSpeciality)
    {
        return dataConnection.DeleteAsync(councilSpeciality);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.CouncilSpecialities.AnyAsync(cs => cs.Id == id);
    }

    public Task<List<CouncilSpeciality>> GetAllAsync(
        int page,
        int pageSize,
        Guid? specialityScienceBranchId = null,
        Guid? councilId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilSpeciality> councilSpecialities = dataConnection
            .CouncilSpecialities
            .LoadWith(cs => cs.Council)
            .LoadWith(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScientificSpeciality)
            .LoadWith(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScienceBranch);

        if (specialityScienceBranchId is not null)
        {
            councilSpecialities = councilSpecialities.Where(cs => cs.SpecialityScienceBranchId == specialityScienceBranchId);
        }

        if (councilId is not null)
        {
            councilSpecialities = councilSpecialities.Where(cs => cs.CouncilId == councilId);
        }

        if (ignoreIrrelevant)
        {
            councilSpecialities = councilSpecialities.Where(cs => !cs.Irrelevant);
        }

        return councilSpecialities
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<CouncilSpeciality?> GetByIdAsync(Guid id)
    {
        return dataConnection
            .CouncilSpecialities
            .LoadWith(cs => cs.Council)
            .LoadWith(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScientificSpeciality)
            .LoadWith(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScienceBranch)
            .SingleOrDefaultAsync(cs => cs.Id == id);
    }

    public Task<int> GetCountAsync(
        Guid? specialityScienceBranchId = null, 
        Guid? councilId = null, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilSpeciality> councilSpecialities = dataConnection.CouncilSpecialities;

        if (specialityScienceBranchId is not null)
        {
            councilSpecialities = councilSpecialities.Where(cs => cs.SpecialityScienceBranchId == specialityScienceBranchId);
        }

        if (councilId is not null)
        {
            councilSpecialities = councilSpecialities.Where(cs => cs.CouncilId == councilId);
        }

        if (ignoreIrrelevant)
        {
            councilSpecialities = councilSpecialities.Where(cs => !cs.Irrelevant);
        }

        return councilSpecialities.CountAsync();
    }

    public Task UpdateAsync(CouncilSpeciality councilSpeciality)
    {
        return dataConnection.UpdateAsync(councilSpeciality);
    }
}
