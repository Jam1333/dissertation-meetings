using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class DissertationMeetingResultRepository(
    AppDataConnection dataConnection) : IDissertationMeetingResultRepository
{
    public Task CreateAsync(DissertationMeetingResult dissertationMeetingResult)
    {
        return dataConnection.InsertAsync(dissertationMeetingResult);
    }

    public Task DeleteAsync(DissertationMeetingResult dissertationMeetingResult)
    {
        return dataConnection.DeleteAsync(dissertationMeetingResult);
    }

    public Task<bool> ExistsByDissertationMeetingId(Guid dissertationMeetingId)
    {
        return dataConnection.DissertationMeetingResults.AnyAsync(dmr => dmr.DissertationMeetingId == dissertationMeetingId);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.DissertationMeetingResults.AnyAsync(dmr => dmr.Id == id);
    }

    public Task<List<DissertationMeetingResult>> GetAllAsync(int page, int pageSize, bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeetingResult> dissertationMeetingResults = dataConnection.DissertationMeetingResults;

        if (ignoreIrrelevant)
        {
            dissertationMeetingResults = dissertationMeetingResults.Where(dmr => !dmr.Irrelevant);
        }

        return dataConnection.DissertationMeetingResults
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<DissertationMeetingResult?> GetByDissertationMeetingIdAsync(Guid dissertationMeetingId)
    {
        return dataConnection.DissertationMeetingResults.SingleOrDefaultAsync(dmr => dmr.DissertationMeetingId == dissertationMeetingId);
    }

    public Task<DissertationMeetingResult?> GetByIdAsync(Guid id)
    {
        return dataConnection.DissertationMeetingResults.SingleOrDefaultAsync(dmr => dmr.Id == id);
    }

    public Task<int> GetCountAsync(bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeetingResult> dissertationMeetingResults = dataConnection.DissertationMeetingResults;

        if (ignoreIrrelevant)
        {
            dissertationMeetingResults = dissertationMeetingResults.Where(dmr => !dmr.Irrelevant);
        }

        return dissertationMeetingResults.CountAsync();
    }

    public Task UpdateAsync(DissertationMeetingResult dissertationMeetingResult)
    {
        return dataConnection.UpdateAsync(dissertationMeetingResult);
    }
}
