using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ScientificSpecialtiesGroupRepository(
    AppDataConnection appDataConnection) : IScientificSpecialitiesGroupRepository
{
    public Task CreateAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup)
    {
        return appDataConnection.InsertAsync(scientificSpecialitiesGroup);
    }

    public Task DeleteAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup)
    {
        return appDataConnection.DeleteAsync(scientificSpecialitiesGroup);
    }

    public Task<bool> ExistsByCipherAsync(string cipher)
    {
        return appDataConnection.ScientificSpecialitiesGroups.AnyAsync(ssg => ssg.Cipher == cipher);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return appDataConnection.ScientificSpecialitiesGroups.AnyAsync(ssg => ssg.Id == id);
    }

    public Task<List<ScientificSpecialitiesGroup>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? scienceFieldId = null,
        bool includeScientificSpecialities = false, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScientificSpecialitiesGroup> scientificSpecialitiesGroups = appDataConnection.ScientificSpecialitiesGroups;

        if (searchTerm is not null)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => ssg.Cipher.Contains(searchTerm) || ssg.Name.Contains(searchTerm));
        }

        if (scienceFieldId is not null)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => ssg.ScienceFieldId == scienceFieldId);
        }

        if (includeScientificSpecialities)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.LoadWithProjection(ssg => ssg.ScientificSpecialities);
        }

        if (ignoreIrrelevant)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => !ssg.Irrelevant);
        }

        return scientificSpecialitiesGroups.ApplyPagination(page, pageSize).ToListAsync();
    }

    public Task<ScientificSpecialitiesGroup?> GetByIdAsync(Guid id, bool includeScientificSpecialities = false)
    {
        IQueryable<ScientificSpecialitiesGroup> scientificSpecialitiesGroups = appDataConnection.ScientificSpecialitiesGroups;

        if (includeScientificSpecialities)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.LoadWithProjection(ssg => ssg.ScientificSpecialities);
        }

        return scientificSpecialitiesGroups.SingleOrDefaultAsync(ssg => ssg.Id == id);
    }

    public Task<int> GetCountAsync(
        string? searchTerm,
        Guid? scienceFieldId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScientificSpecialitiesGroup> scientificSpecialitiesGroups = appDataConnection.ScientificSpecialitiesGroups;

        if (searchTerm is not null)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => ssg.Cipher.Contains(searchTerm) || ssg.Name.Contains(searchTerm));
        }

        if (scienceFieldId is not null)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => ssg.ScienceFieldId == scienceFieldId);
        }

        if (ignoreIrrelevant)
        {
            scientificSpecialitiesGroups = scientificSpecialitiesGroups.Where(ssg => !ssg.Irrelevant);
        }

        return scientificSpecialitiesGroups.CountAsync();
    }

    public Task UpdateAsync(ScientificSpecialitiesGroup scientificSpecialitiesGroup)
    {
        return appDataConnection.UpdateAsync(scientificSpecialitiesGroup);
    }
}
