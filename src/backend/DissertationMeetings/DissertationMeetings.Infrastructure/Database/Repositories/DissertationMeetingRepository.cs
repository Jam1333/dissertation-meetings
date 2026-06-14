using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class DissertationMeetingRepository(
    AppDataConnection dataConnection) : IDissertationMeetingRepository
{
    public Task CreateAsync(DissertationMeeting dissertationMeeting)
    {
        return dataConnection.InsertAsync(dissertationMeeting);
    }

    public Task DeleteAsync(DissertationMeeting dissertationMeeting)
    {
        return dataConnection.DeleteAsync(dissertationMeeting);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.DissertationMeetings.AnyAsync(dm => dm.Id == id);
    }

    public Task<List<DissertationMeeting>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? applicantId = null,
        Guid? councilSpecialityId = null,
        Guid? councilId = null,
        bool includeMembers = false,
        DateTime? startDateTime = null,
        DateTime? endDateTime = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeeting> dissertationMeetings = dataConnection
            .DissertationMeetings
            .LoadWith(dm => dm.DissertationMeetingResult)
            .LoadWith(dm => dm.Applicant)
            .ThenLoad(a => a.Researcher)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.Council)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScienceBranch)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScientificSpeciality);

        if (searchTerm is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(
                dm => 
                    dm.Topic.Contains(searchTerm) ||
                    dm.DissertationType.Contains(searchTerm) ||
                    dm.DefencePlace.Contains(searchTerm));
        }

        if (applicantId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.ApplicantId == applicantId);
        }

        if (councilSpecialityId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.CouncilSpecialityId == councilSpecialityId);
        }

        if (councilId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.CouncilSpeciality.CouncilId == councilId);
        }

        if (includeMembers)
        {
            dissertationMeetings = dissertationMeetings.LoadWithProjection(dm => dm.MeetingMembers);
        }

        if (startDateTime is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.DefenceDateTime >= startDateTime);
        }

        if (endDateTime is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.DefenceDateTime <= endDateTime);
        }

        if (ignoreIrrelevant)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => !dm.Irrelevant);
        }

        return dissertationMeetings
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public async Task<DissertationMeeting?> GetByIdAsync(Guid id, bool includeMembers = false, bool includeDocuments = false)
    {
        DissertationMeeting? dissertationMeeting = await dataConnection
            .DissertationMeetings
            .LoadWith(dm => dm.DissertationMeetingResult)
            .LoadWith(dm => dm.Applicant)
            .ThenLoad(a => a.Researcher)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.Council)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScienceBranch)
            .LoadWith(dm => dm.CouncilSpeciality)
            .ThenLoad(cs => cs.SpecialityScienceBranch)
            .ThenLoad(ssb => ssb.ScientificSpeciality)
            .SingleOrDefaultAsync(dm => dm.Id == id);

        if (dissertationMeeting is null)
        {
            return null;
        }

        if (includeMembers)
        {
            dissertationMeeting.MeetingMembers = await dataConnection
                .MeetingMembers
                .Where(mm => mm.DissertationMeetingId == id)
                .LoadWith(mm => mm.MeetingMemberRole)
                .LoadWith(mm => mm.CouncilMember)
                .ThenLoad(mm => mm.CouncilMemberRole)
                .LoadWith(mm => mm.CouncilMember)
                .ThenLoad(mm => mm.Expert)
                .ToArrayAsync();
        }

        if (includeDocuments)
        {
            dissertationMeeting.DissertationMeetingDocuments = await dataConnection
                .DissertationMeetingDocuments
                .Where(dmd => dmd.DissertationMeetingId == id)
                .ToArrayAsync();
        }

        return dissertationMeeting;
    }

    public Task<int> GetCountAsync(
        string? searchTerm = null, 
        Guid? applicantId = null, 
        Guid? councilSpecialityId = null,
        Guid? councilId = null,
        DateTime? startDateTime = null,
        DateTime? endDateTime = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<DissertationMeeting> dissertationMeetings = dataConnection.DissertationMeetings;

        if (searchTerm is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(
                dm =>
                    dm.Topic.Contains(searchTerm) ||
                    dm.DissertationType.Contains(searchTerm) ||
                    dm.DefencePlace.Contains(searchTerm));
        }

        if (applicantId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.ApplicantId == applicantId);
        }

        if (councilSpecialityId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.CouncilSpecialityId == councilSpecialityId);
        }

        if (councilId is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.CouncilSpeciality.CouncilId == councilId);
        }

        if (startDateTime is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.DefenceDateTime >= startDateTime);
        }

        if (endDateTime is not null)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => dm.DefenceDateTime <= endDateTime);
        }

        if (ignoreIrrelevant)
        {
            dissertationMeetings = dissertationMeetings.Where(dm => !dm.Irrelevant);
        }

        return dissertationMeetings.CountAsync();
    }

    public Task UpdateAsync(DissertationMeeting dissertationMeeting)
    {
        return dataConnection.UpdateAsync(dissertationMeeting);
    }
}
