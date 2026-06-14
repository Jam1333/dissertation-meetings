using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ResearcherRepository(
    AppDataConnection dataConnection) : IResearcherRepository
{
    public Task CreateAsync(Researcher researcher)
    {
        return dataConnection.InsertAsync(researcher);
    }

    public Task DeleteAsync(Researcher researcher)
    {
        return dataConnection.DeleteAsync(researcher);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.Researchers.AnyAsync(r => r.Id == id);
    }

    public Task<List<Researcher>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<Researcher> researchers = dataConnection.Researchers;

        if (searchTerm is not null)
        {
            researchers = researchers.Where(r => r.Name.Contains(searchTerm) || r.Surname.Contains(searchTerm) || r.Patronymic.Contains(searchTerm));
        }

        if (includeVoiceSample)
        {
            researchers = researchers.LoadWith(r => r.ResearcherVoiceSamples);
        }

        if (ignoreIrrelevant)
        {
            researchers = researchers.LoadWith(r => !r.Irrelevant);
        }

        return researchers
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<Researcher?> GetByIdAsync(Guid id, bool includeVoiceSample = false)
    {
        IQueryable<Researcher> researchers = dataConnection.Researchers;

        if (includeVoiceSample)
        {
            researchers = researchers.LoadWith(r => r.ResearcherVoiceSamples);
        }

        return researchers.SingleOrDefaultAsync(r => r.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm, bool ignoreIrrelevant = false)
    {
        IQueryable<Researcher> researchers = dataConnection.Researchers;

        if (searchTerm is not null)
        {
            researchers = researchers.Where(r => r.Name.Contains(searchTerm) || r.Surname.Contains(searchTerm) || r.Patronymic.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            researchers = researchers.LoadWith(r => !r.Irrelevant);
        }

        return researchers.CountAsync();
    }

    public Task UpdateAsync(Researcher researcher)
    {
        return dataConnection.UpdateAsync(researcher);
    }
}
