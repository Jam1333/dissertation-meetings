using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ResearcherVoiceSampleRepository(
    AppDataConnection dataConnection) : IResearcherVoiceSampleRepository
{
    public Task CreateAsync(ResearcherVoiceSample researcherVoiceSample)
    {
        return dataConnection.InsertAsync(researcherVoiceSample);
    }

    public Task DeleteAsync(Guid id)
    {
        return dataConnection.ResearcherVoiceSamples
            .Where(rvs => rvs.Id == id)
            .DeleteAsync();
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ResearcherVoiceSamples.AnyAsync(rvs => rvs.Id == id);
    }

    public Task<List<ResearcherVoiceSample>> GetAllAsync(
        int page, 
        int pageSize,
        Guid? researcherId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ResearcherVoiceSample> researcherVoiceSamples = dataConnection.ResearcherVoiceSamples;

        if (researcherId is not null)
        {
            researcherVoiceSamples = researcherVoiceSamples.Where(rvs => rvs.ResearcherId == researcherId);
        }

        if (ignoreIrrelevant)
        {
            researcherVoiceSamples = researcherVoiceSamples.Where(rvs => !rvs.Irrelevant);
        }

        return researcherVoiceSamples
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<ResearcherVoiceSample?> GetByIdAsync(Guid id)
    {
        return dataConnection.ResearcherVoiceSamples.SingleOrDefaultAsync(rvs => rvs.Id == id);
    }

    public Task<ResearcherVoiceSample?> GetByResearcherIdAsync(Guid researcherId)
    {
        return dataConnection.ResearcherVoiceSamples.SingleOrDefaultAsync(rvs => rvs.ResearcherId == researcherId);
    }

    public Task<int> GetCountAsync(
        Guid? researcherId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ResearcherVoiceSample> researcherVoiceSamples = dataConnection.ResearcherVoiceSamples;

        if (researcherId is not null)
        {
            researcherVoiceSamples = researcherVoiceSamples.Where(rvs => rvs.ResearcherId == researcherId);
        }

        if (ignoreIrrelevant)
        {
            researcherVoiceSamples = researcherVoiceSamples.Where(rvs => !rvs.Irrelevant);
        }

        return researcherVoiceSamples.CountAsync();
    }

    public Task UpdateAsync(ResearcherVoiceSample researcherVoiceSample)
    {
        return dataConnection.UpdateAsync(researcherVoiceSample);
    }
}
