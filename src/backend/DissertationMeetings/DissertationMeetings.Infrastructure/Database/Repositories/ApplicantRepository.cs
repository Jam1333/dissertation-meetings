using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class ApplicantRepository(
    AppDataConnection dataConnection) : IApplicantRepository
{
    public Task CreateAsync(Applicant applicant)
    {
        return dataConnection.InsertAsync(applicant);
    }

    public Task DeleteAsync(Applicant applicant)
    {
        return dataConnection.DeleteAsync(applicant);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.Applicants.AnyAsync(a => a.Id == id);
    }

    public Task<List<Applicant>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? researcherId = null,
        bool includeApplicantDocuments = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<Applicant> applicants = dataConnection
            .Applicants
            .LoadWith(a => a.Researcher);

        if (searchTerm is not null)
        {
            applicants = applicants.Where(a => a.Degree.Contains(searchTerm));
        }

        if (researcherId is not null)
        {
            applicants = applicants.Where(a => a.ResearcherId == researcherId);
        }

        if (ignoreIrrelevant)
        {
            applicants = applicants.Where(a => !a.Irrelevant);
        }

        if (includeApplicantDocuments)
        {
            applicants = applicants.LoadWithProjection(a => a.ApplicantDocuments);
        }

        return applicants
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public async Task<Applicant?> GetByIdAsync(
        Guid id, 
        bool includeApplicantDocuments = false, 
        bool includeVoiceSamples = false)
    {
        IQueryable<Applicant> applicants = dataConnection
            .Applicants
            .LoadWith(a => a.Researcher);

        if (includeApplicantDocuments)
        {
            applicants = applicants.LoadWithProjection(a => a.ApplicantDocuments);
        }

        Applicant? applicant = await applicants.SingleOrDefaultAsync(a => a.Id == id);

        if (applicant is null)
        {
            return null; 
        }

        if (includeVoiceSamples)
        {
            applicant.Researcher.ResearcherVoiceSamples = await dataConnection
                .ResearcherVoiceSamples
                .Where(rvs => rvs.ResearcherId == applicant.Researcher.Id)
                .ToArrayAsync();
        }

        return applicant;
    }

    public Task<int> GetCountAsync(
        string? searchTerm = null, 
        Guid? researcherId = null, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<Applicant> applicants = dataConnection.Applicants;

        if (searchTerm is not null)
        {
            applicants = applicants.Where(a => a.Degree.Contains(searchTerm));
        }

        if (researcherId is not null)
        {
            applicants = applicants.Where(a => a.ResearcherId == researcherId);
        }

        if (ignoreIrrelevant)
        {
            applicants = applicants.Where(a => !a.Irrelevant);
        }

        return applicants.CountAsync();
    }

    public Task UpdateAsync(Applicant applicant)
    {
        return dataConnection.UpdateAsync(applicant);
    }
}
