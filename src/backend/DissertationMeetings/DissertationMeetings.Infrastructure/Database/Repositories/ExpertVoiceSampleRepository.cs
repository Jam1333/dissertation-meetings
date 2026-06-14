using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ExpertVoiceSampleRepository(
    AppDataConnection dataConnection) : IExpertVoiceSampleRepository
{
    public Task CreateAsync(ExpertVoiceSample expertVoiceSample)
    {
        return dataConnection.InsertAsync(expertVoiceSample);
    }

    public Task DeleteAsync(Guid id)
    {
        return dataConnection.ExpertVoiceSamples
            .Where(evs => evs.Id == id)
            .DeleteAsync();
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ExpertVoiceSamples.AnyAsync(evs => evs.Id == id);
    }

    public Task<List<ExpertVoiceSample>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? expertId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ExpertVoiceSample> expertVoiceSamples = dataConnection.ExpertVoiceSamples;

        if (expertId is not null)
        {
            expertVoiceSamples = expertVoiceSamples.Where(evs => evs.ExpertId == expertId);
        }

        if (ignoreIrrelevant)
        {
            expertVoiceSamples = expertVoiceSamples.Where(evs => !evs.Irrelevant);
        }

        return expertVoiceSamples
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<ExpertVoiceSample?> GetByIdAsync(Guid id)
    {
        return dataConnection.ExpertVoiceSamples.SingleOrDefaultAsync(evs => evs.Id == id);
    }

    public Task<ExpertVoiceSample?> GetByIdExpertIdAsync(Guid expertId)
    {
        return dataConnection.ExpertVoiceSamples.SingleOrDefaultAsync(evs => evs.ExpertId == expertId);
    }

    public Task<int> GetCountAsync(
        Guid? expertId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ExpertVoiceSample> expertVoiceSamples = dataConnection.ExpertVoiceSamples;

        if (expertId is not null)
        {
            expertVoiceSamples = expertVoiceSamples.Where(evs => evs.ExpertId == expertId);
        }

        if (ignoreIrrelevant)
        {
            expertVoiceSamples = expertVoiceSamples.Where(evs => !evs.Irrelevant);
        }

        return expertVoiceSamples.CountAsync();
    }

    public Task UpdateAsync(ExpertVoiceSample expertVoiceSample)
    {
        return dataConnection.UpdateAsync(expertVoiceSample);
    }
}
