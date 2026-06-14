using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ApplicantDocumentRepository(
    AppDataConnection dataConnection) : IApplicantDocumentRepository
{
    public Task CreateAsync(ApplicantDocument applicantDocument)
    {
        return dataConnection.InsertAsync(applicantDocument);
    }

    public Task DeleteAsync(ApplicantDocument applicantDocument)
    {
        return dataConnection.DeleteAsync(applicantDocument);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.ApplicantDocuments.AnyAsync(ad => ad.Id == id);
    }

    public Task<List<ApplicantDocument>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? applicantId = null, 
        bool includeFileContent = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<ApplicantDocument> applicantDocuments = dataConnection.ApplicantDocuments;

        if (searchTerm is not null)
        {
            applicantDocuments = applicantDocuments.Where(ad => ad.DocumentName.Contains(searchTerm));
        }

        if (applicantId is not null)
        {
            applicantDocuments = applicantDocuments.Where(ad => ad.ApplicantId == applicantId);
        }

        if (ignoreIrrelevant)
        {
            applicantDocuments = applicantDocuments.Where(ad => !ad.Irrelevant);
        }

        List<string> ignoredColums = [nameof(ApplicantDocument.Applicant)];

        if (!includeFileContent)
        {
            ignoredColums.Add(nameof(ApplicantDocument.FileContent));
        }

        applicantDocuments = applicantDocuments.IgnoreProperty(ignoredColums);

        return applicantDocuments
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<ApplicantDocument?> GetByIdAsync(Guid id, bool includeFileContent = false)
    {
        IQueryable<ApplicantDocument> applicantDocuments = dataConnection.ApplicantDocuments;

        List<string> ignoredColums = [nameof(ApplicantDocument.Applicant)];

        if (!includeFileContent)
        {
            ignoredColums.Add(nameof(ApplicantDocument.FileContent));
        }

        applicantDocuments = applicantDocuments.IgnoreProperty(ignoredColums);

        return applicantDocuments.SingleOrDefaultAsync(ad => ad.Id == id);
    }

    public Task<int> GetCountAsync(
        string? searchTerm = null, 
        Guid? applicantId = null, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<ApplicantDocument> applicantDocuments = dataConnection.ApplicantDocuments;

        if (searchTerm is not null)
        {
            applicantDocuments = applicantDocuments.Where(ad => ad.DocumentName.Contains(searchTerm));
        }

        if (applicantId is not null)
        {
            applicantDocuments = applicantDocuments.Where(ad => ad.ApplicantId == applicantId);
        }

        if (ignoreIrrelevant)
        {
            applicantDocuments = applicantDocuments.Where(ad => !ad.Irrelevant);
        }

        return applicantDocuments.CountAsync();
    }

    public Task UpdateAsync(ApplicantDocument applicantDocument)
    {
        return dataConnection.ApplicantDocuments
            .Where(ad => ad.Id == applicantDocument.Id)
            .Set(ad => ad.DocumentName, applicantDocument.DocumentName)
            .Set(ad => ad.Irrelevant, applicantDocument.Irrelevant)
            .UpdateAsync();
    }
}
