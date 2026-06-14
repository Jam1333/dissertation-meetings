using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class CouncilMemberRepository(
    AppDataConnection dataConnection) : ICouncilMemberRepository
{
    public Task CreateAsync(CouncilMember councilMember)
    {
        return dataConnection.InsertAsync(councilMember);
    }

    public Task DeleteAsync(CouncilMember councilMember)
    {
        return dataConnection.DeleteAsync(councilMember);
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        return dataConnection.CouncilMembers.AnyAsync(cm => cm.Id == id);
    }

    public Task<List<CouncilMember>> GetAllAsync(
        int page, 
        int pageSize,
        Guid? councilId = null, 
        Guid? expertId = null,
        Guid? councilMemberRoleId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilMember> councilMembers = dataConnection
            .CouncilMembers
            .LoadWith(cm => cm.CouncilMemberRole)
            .LoadWith(cm => cm.Expert);

        if (councilId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.CouncilId == councilId);
        }

        if (expertId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.ExpertId == expertId);
        }

        if (councilMemberRoleId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.CouncilMemberRoleId == councilMemberRoleId);
        }

        if (ignoreIrrelevant)
        {
            councilMembers = councilMembers.Where(cm => !cm.Irrelevant);
        }

        return councilMembers
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<CouncilMember?> GetByIdAsync(Guid id)
    {
        return dataConnection
            .CouncilMembers
            .LoadWith(cm => cm.CouncilMemberRole)
            .LoadWith(cm => cm.Expert)
            .SingleOrDefaultAsync(cm => cm.Id == id);
    }

    public Task<int> GetCountAsync(
        Guid? councilId = null, 
        Guid? expertId = null,
        Guid? councilMemberRoleId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<CouncilMember> councilMembers = dataConnection.CouncilMembers;

        if (councilId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.CouncilId == councilId);
        }

        if (expertId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.ExpertId == expertId);
        }

        if (councilMemberRoleId is not null)
        {
            councilMembers = councilMembers.Where(cm => cm.CouncilMemberRoleId == councilMemberRoleId);
        }

        if (ignoreIrrelevant)
        {
            councilMembers = councilMembers.Where(cm => !cm.Irrelevant);
        }

        return councilMembers.CountAsync();
    }

    public Task UpdateAsync(CouncilMember councilMember)
    {
        return dataConnection.UpdateAsync(councilMember);
    }
}
