using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class MeetingMemberRoleRepository(
    AppDataConnection dataConnection) : IMeetingMemberRoleRepository
{
    public Task CreateAsync(MeetingMemberRole meetingMemberRole)
    {
        return dataConnection.InsertAsync(meetingMemberRole);
    }

    public Task DeleteAsync(MeetingMemberRole meetingMemberRole)
    {
        return dataConnection.DeleteAsync(meetingMemberRole);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.MeetingMemberRoles.AnyAsync(mmr => mmr.Id == id);
    }

    public Task<List<MeetingMemberRole>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<MeetingMemberRole> meetingMemberRoles = dataConnection.MeetingMemberRoles;

        if (searchTerm is not null)
        {
            meetingMemberRoles = meetingMemberRoles.Where(mmr => mmr.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            meetingMemberRoles = meetingMemberRoles.Where(mmr => !mmr.Irrelevant);
        }

        return meetingMemberRoles
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<MeetingMemberRole?> GetByIdAsync(Guid id)
    {
        return dataConnection.MeetingMemberRoles.SingleOrDefaultAsync(mmr => mmr.Id == id);
    }

    public Task<int> GetCountAsync(string? searchTerm = null, bool ignoreIrrelevant = false)
    {
        IQueryable<MeetingMemberRole> meetingMemberRoles = dataConnection.MeetingMemberRoles;

        if (searchTerm is not null)
        {
            meetingMemberRoles = meetingMemberRoles.Where(mmr => mmr.Name.Contains(searchTerm));
        }

        if (ignoreIrrelevant)
        {
            meetingMemberRoles = meetingMemberRoles.Where(mmr => !mmr.Irrelevant);
        }

        return meetingMemberRoles.CountAsync();
    }

    public Task UpdateAsync(MeetingMemberRole meetingMemberRole)
    {
        return dataConnection.UpdateAsync(meetingMemberRole);
    }
}
