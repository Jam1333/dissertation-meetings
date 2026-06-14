using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ScienceFieldRepository(
    AppDataConnection dataConnection) : IScienceFieldRepository
{
    public Task CreateAsync(ScienceField scienceField)
    {
        return dataConnection.InsertAsync(scienceField);
    }

    public Task DeleteAsync(ScienceField scienceField)
    {
        return dataConnection.DeleteAsync(scienceField);
    }

    public Task<bool> ExistsByCipherAsync(string cipher)
    {
        return dataConnection.ScienceFields.AnyAsync(sf => sf.Cipher == cipher);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ScienceFields.AnyAsync(sf => sf.Id == id);
    }

    public Task<List<ScienceField>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool includeScientificSpecialityGroups = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ScienceField> scienceFields = dataConnection.ScienceFields;

        if (searchTerm is not null)
        {
            scienceFields = scienceFields.Where(sf => sf.Cipher.Contains(searchTerm) || sf.Name.Contains(searchTerm));
        }

        if (includeScientificSpecialityGroups)
        {
            scienceFields = scienceFields.LoadWithProjection(sf => sf.ScientificSpecialitiesGroups);
        }

        if (ignoreIrrelevant) 
        {
            scienceFields = scienceFields.Where(sf => !sf.Irrelevant);
        }

        return scienceFields.ApplyPagination(page, pageSize).ToListAsync();
    }

    public Task<ScienceField?> GetByIdAsync(Guid id, bool includeScientificSpecialityGroups = false)
    {
        IQueryable<ScienceField> scienceFields = dataConnection.ScienceFields;

        if (includeScientificSpecialityGroups)
        {
            scienceFields = scienceFields.LoadWithProjection(sf => sf.ScientificSpecialitiesGroups);
        }

        return scienceFields.SingleOrDefaultAsync(sf => sf.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false)
    {
        IQueryable<ScienceField> scienceFields = dataConnection.ScienceFields;

        if (searchTerm is not null)
        {
            scienceFields = scienceFields.Where(sf => sf.Cipher.Contains(searchTerm) || sf.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            scienceFields = scienceFields.Where(sf => !sf.Irrelevant);
        }

        return scienceFields.CountAsync();
    }

    public Task UpdateAsync(ScienceField scienceField)
    {
        return dataConnection.UpdateAsync(scienceField);
    }
}
