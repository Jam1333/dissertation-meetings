using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ExpertRepository(
    AppDataConnection dataConnection) : IExpertRepository
{
    public Task CreateAsync(Expert expert)
    {
        return dataConnection.InsertAsync(expert);
    }

    public Task DeleteAsync(Expert expert)
    {
        return dataConnection.DeleteAsync(expert);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.Experts.AnyAsync(e => e.Id == id);
    }

    public Task<List<Expert>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<Expert> experts = dataConnection.Experts;

        if (searchTerm is not null)
        {
            experts = experts.Where(e => e.Name.Contains(searchTerm) || e.Surname.Contains(searchTerm) || e.Patronymic.Contains(searchTerm));
        }

        if (includeVoiceSample)
        {
            experts = experts.LoadWith(e => e.ExpertVoiceSamples);
        }

        if (ignoreIrrelevant)
        {
            experts = experts.Where(e => !e.Irrelevant);
        }

        return experts
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<Expert?> GetByIdAsync(Guid id, bool includeVoiceSample = false)
    {
        IQueryable<Expert> experts = dataConnection.Experts;

        if (includeVoiceSample)
        {
            experts = experts.LoadWith(e => e.ExpertVoiceSamples);
        }

        return experts.SingleOrDefaultAsync(e => e.Id == id);
    }

    public Task<int> GetCountAsync(
        string? searchTerm = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<Expert> experts = dataConnection.Experts;

        if (searchTerm is not null)
        {
            experts = experts.Where(e => e.Name.Contains(searchTerm) || e.Surname.Contains(searchTerm) || e.Patronymic.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            experts = experts.Where(e => !e.Irrelevant);
        }

        return experts.CountAsync();
    }

    public Task UpdateAsync(Expert expert)
    {
        return dataConnection.UpdateAsync(expert);
    }
}
