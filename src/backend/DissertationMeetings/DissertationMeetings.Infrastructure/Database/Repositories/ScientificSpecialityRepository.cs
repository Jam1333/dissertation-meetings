using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ScientificSpecialityRepository(
    AppDataConnection dataConnection) : IScientificSpecialityRepository
{
    public Task CreateAsync(ScientificSpeciality scientificSpeciality)
    {
        return dataConnection.InsertAsync(scientificSpeciality);
    }

    public Task DeleteAsync(ScientificSpeciality scientificSpeciality)
    {
        return dataConnection.DeleteAsync(scientificSpeciality);
    }

    public Task<bool> ExistsByCipherAsync(string cipher)
    {
        return dataConnection.ScientificSpecialities.AnyAsync(ss => ss.Cipher == cipher);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ScientificSpecialities.AnyAsync(ss => ss.Id == id);
    }

    public Task<List<ScientificSpeciality>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? scientificSpecialitiesGroup = null,
        bool includeSpecialityScienceBranches = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScientificSpeciality> scientificSpecialities = dataConnection.ScientificSpecialities;

        if (searchTerm is not null)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => ss.Cipher.Contains(searchTerm) || ss.Name.Contains(searchTerm));
        }

        if (scientificSpecialitiesGroup is not null)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => ss.ScientificSpecialitiesGroupId == scientificSpecialitiesGroup);
        }

        if (includeSpecialityScienceBranches)
        {
            scientificSpecialities = scientificSpecialities.LoadWithProjection(ss => ss.SpecialityScienceBranches);
        }

        if (ignoreIrrelevant)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => !ss.Irrelevant);
        }

        return scientificSpecialities
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public async Task<ScientificSpeciality?> GetByIdAsync(Guid id, bool includeSpecialityScienceBranches = false)
    {
        IQueryable<ScientificSpeciality> scientificSpecialities = dataConnection.ScientificSpecialities;

        var scientificSpeciality = await scientificSpecialities.SingleOrDefaultAsync(ss => ss.Id == id);

        if (scientificSpeciality is not null && includeSpecialityScienceBranches)
        {
            scientificSpeciality.SpecialityScienceBranches = await dataConnection.SpecialityScienceBranches
                .Where(ssb => ssb.ScientificSpecialityId == id)
                .LoadWith(ssb => ssb.ScienceBranch)
                .ToListAsync();
        }

        return scientificSpeciality;
    }

    public Task<int> GetCountAsync(
        string? searchTerm,
        Guid? scientificSpecialitiesGroup = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScientificSpeciality> scientificSpecialities = dataConnection.ScientificSpecialities;

        if (searchTerm is not null)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => ss.Cipher.Contains(searchTerm) || ss.Name.Contains(searchTerm));
        }

        if (scientificSpecialitiesGroup is not null)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => ss.ScientificSpecialitiesGroupId == scientificSpecialitiesGroup);
        }

        if (ignoreIrrelevant)
        {
            scientificSpecialities = scientificSpecialities.Where(ss => !ss.Irrelevant);
        }

        return scientificSpecialities.CountAsync();
    }

    public Task UpdateAsync(ScientificSpeciality scientificSpeciality)
    {
        return dataConnection.UpdateAsync(scientificSpeciality);
    }
}
