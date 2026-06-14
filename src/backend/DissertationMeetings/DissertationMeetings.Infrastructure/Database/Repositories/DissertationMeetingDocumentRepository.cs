using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class DissertationMeetingDocumentRepository(
    AppDataConnection dataConnection) : IDissertationMeetingDocumentRepository
{
    public Task CreateAsync(DissertationMeetingDocument dissertationMeetingDocument)
    {
        return dataConnection.InsertAsync(dissertationMeetingDocument);
    }

    public Task DeleteAsync(DissertationMeetingDocument dissertationMeetingDocument)
    {
        return dataConnection.DeleteAsync(dissertationMeetingDocument);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.DissertationMeetingDocuments.AnyAsync(dmd => dmd.Id == id);
    }

    public Task<List<DissertationMeetingDocument>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? disserationMeetingId = null, 
        bool includeFileContent = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeetingDocument> dissertationMeetingDocuments = dataConnection.DissertationMeetingDocuments;

        if (searchTerm is not null)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(
                dmd => 
                    dmd.DocumentName.Contains(searchTerm) || 
                    dmd.FileName.Contains(searchTerm)
                );
        }

        if (disserationMeetingId is not null)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(dmd => dmd.DissertationMeetingId == disserationMeetingId);
        }

        if (ignoreIrrelevant)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(dmd => !dmd.Irrelevant);
        }

        List<string> ignoredColums = [nameof(DissertationMeetingDocument.DissertationMeeting)];

        if (!includeFileContent)
        {
            ignoredColums.Add(nameof(DissertationMeetingDocument.FileContent));
        }

        return dissertationMeetingDocuments
            .IgnoreProperty(ignoredColums)
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<DissertationMeetingDocument?> GetByIdAsync(
        Guid id, 
        bool includeFileContent = false)
    {
        IQueryable<DissertationMeetingDocument> dissertationMeetingDocuments = dataConnection.DissertationMeetingDocuments;

        List<string> ignoredColums = [nameof(DissertationMeetingDocument.DissertationMeeting)];

        if (!includeFileContent)
        {
            ignoredColums.Add(nameof(DissertationMeetingDocument.FileContent));
        }

        return dissertationMeetingDocuments
            .IgnoreProperty(ignoredColums)
            .SingleOrDefaultAsync(dmd => dmd.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm = null, Guid? disserationMeetingId = null, bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeetingDocument> dissertationMeetingDocuments = dataConnection.DissertationMeetingDocuments;

        if (searchTerm is not null)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(
                dmd =>
                    dmd.DocumentName.Contains(searchTerm) ||
                    dmd.FileName.Contains(searchTerm)
                );
        }

        if (disserationMeetingId is not null)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(dmd => dmd.DissertationMeetingId == disserationMeetingId);
        }

        if (ignoreIrrelevant)
        {
            dissertationMeetingDocuments = dissertationMeetingDocuments.Where(dmd => !dmd.Irrelevant);
        }

        return dissertationMeetingDocuments.CountAsync();
    }

    public Task UpdateAsync(DissertationMeetingDocument dissertationMeetingDocument)
    {
        
        return dataConnection
            .DissertationMeetingDocuments
            .Where(dmd => dmd.Id == dissertationMeetingDocument.Id)
            .Set(dmd => dmd.DocumentName, dissertationMeetingDocument.DocumentName)
            .Set(dmd => dmd.Irrelevant, dissertationMeetingDocument.Irrelevant)
            .UpdateAsync();
    }
}
