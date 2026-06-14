using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10005)]
public sealed class Migration_10005_InitializeTables : Migration
{
    public override void Down()
    {
        Delete.FromTable(DatabaseConstants.ScienceFieldsTable).AllRows();
        Delete.FromTable(DatabaseConstants.ScientificSpecialityGroupsTable).AllRows();
        Delete.FromTable(DatabaseConstants.ScientificSpecialitiesTable).AllRows();
        Delete.FromTable(DatabaseConstants.SpecialityScienceBranchesTable).AllRows();
        Delete.FromTable(DatabaseConstants.ScienceBranchesTable).AllRows();
        Delete.FromTable(DatabaseConstants.ResearchersTable).AllRows();
        Delete.FromTable(DatabaseConstants.ApplicantsTable).AllRows();
        Delete.FromTable(DatabaseConstants.ExpertsTable).AllRows();
        Delete.FromTable(DatabaseConstants.DissertationMeetingsTable).AllRows();
        Delete.FromTable(DatabaseConstants.DissertationMeetingResultsTable).AllRows();
        Delete.FromTable(DatabaseConstants.MeetingMembersTable).AllRows();
        Delete.FromTable(DatabaseConstants.CouncilsTable).AllRows();
        Delete.FromTable(DatabaseConstants.CouncilSpecialitiesTable).AllRows();
        Delete.FromTable(DatabaseConstants.CouncilMembersTable).AllRows();
        Delete.FromTable(DatabaseConstants.CouncilMemberRolesTable).AllRows();
    }

    public override void Up()
    {
        
    }
}
