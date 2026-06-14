using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class MeetingMemberRepository(
    AppDataConnection dataConnection) : IMeetingMemberRepository
{
    public Task CreateAsync(MeetingMember meetingMember)
    {
        return dataConnection.InsertAsync(meetingMember);
    }

    public Task DeleteAsync(MeetingMember meetingMember)
    {
        return dataConnection.DeleteAsync(meetingMember);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.MeetingMembers.AnyAsync(mm => mm.Id == id);
    }

    public Task<List<MeetingMember>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? dissertationMeetingId = null, 
        Guid? councilMemberId = null, 
        Guid? meetingMemberRoleId = null, 
        bool includeVoiceSample = false,
        bool ignoreIrrelevant = false)
    {
        IQueryable<MeetingMember> meetingMembers = dataConnection
            .MeetingMembers
            .LoadWith(mm => mm.MeetingMemberRole)
            .LoadWith(mm => mm.CouncilMember)
            .ThenLoad(mm => mm.CouncilMemberRole)
            .LoadWith(mm => mm.CouncilMember)
            .ThenLoad(mm => mm.Expert);

        if (dissertationMeetingId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.DissertationMeetingId == dissertationMeetingId);
        }

        if (councilMemberId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.CouncilMemberId == councilMemberId);
        }

        if (meetingMemberRoleId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.MeetingMemberRoleId == meetingMemberRoleId);
        }

        if (ignoreIrrelevant)
        {
            meetingMembers = meetingMembers.Where(mm => !mm.Irrelevant);
        }

        if (includeVoiceSample)
        {
            meetingMembers = meetingMembers
                .LoadWith(mm => mm.CouncilMember)
                .ThenLoad(mm => mm.Expert)
                .ThenLoad(mm => mm.ExpertVoiceSamples);
        }

        return meetingMembers
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<MeetingMember?> GetByIdAsync(Guid id, bool includeVoiceSample = false)
    {
        IQueryable<MeetingMember> meetingMembers = dataConnection
            .MeetingMembers
            .LoadWith(mm => mm.MeetingMemberRole)
            .LoadWith(mm => mm.CouncilMember)
            .ThenLoad(mm => mm.CouncilMemberRole)
            .LoadWith(mm => mm.CouncilMember)
            .ThenLoad(mm => mm.Expert);

        if (includeVoiceSample)
        {
            meetingMembers = meetingMembers
                .LoadWith(mm => mm.CouncilMember)
                .ThenLoad(mm => mm.Expert)
                .ThenLoad(mm => mm.ExpertVoiceSamples);
        }

        return meetingMembers.SingleOrDefaultAsync(mm => mm.Id == id);
    }

    public Task<int> GetCountAsync(
        Guid? dissertationMeetingId = null, 
        Guid? councilMemberId = null, 
        Guid? meetingMemberRoleId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<MeetingMember> meetingMembers = dataConnection.MeetingMembers;

        if (dissertationMeetingId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.DissertationMeetingId == dissertationMeetingId);
        }

        if (councilMemberId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.CouncilMemberId == councilMemberId);
        }

        if (meetingMemberRoleId is not null)
        {
            meetingMembers = meetingMembers.Where(mm => mm.MeetingMemberRoleId == meetingMemberRoleId);
        }

        if (ignoreIrrelevant)
        {
            meetingMembers = meetingMembers.Where(mm => !mm.Irrelevant);
        }

        return meetingMembers.CountAsync();
    }

    public Task UpdateAsync(MeetingMember meetingMember)
    {
        return dataConnection.UpdateAsync(meetingMember);
    }
}
