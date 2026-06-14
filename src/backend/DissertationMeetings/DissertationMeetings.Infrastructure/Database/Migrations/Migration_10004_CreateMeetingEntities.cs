using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;
using System.Data;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10004)]
public sealed class CreateMeetingEntities : Migration
{
    public override void Down()
    {
        Delete.Table(DatabaseConstants.CouncilsTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.CouncilSpecialitiesTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.CouncilMemberRolesTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.DissertationMeetingResultsTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.DissertationMeetingDocumentsTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.MeetingMembersTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.MeetingMemberRolesTable).InSchema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        // Tables
        Create.Table(DatabaseConstants.CouncilsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("cipher").AsString().NotNullable().Unique()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("address").AsString().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.CouncilSpecialitiesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("council_id").AsGuid().NotNullable()
            .WithColumn("speciality_science_branch_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.CouncilMemberRolesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("expert_id").AsGuid().NotNullable()
            .WithColumn("council_id").AsGuid().NotNullable()
            .WithColumn("council_member_role_id").AsGuid().Nullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("topic").AsString().NotNullable().Indexed()
            .WithColumn("dissertation_type").AsString().NotNullable()
            .WithColumn("defence_place").AsString().NotNullable()
            .WithColumn("applicant_id").AsGuid().Nullable()
            .WithColumn("council_speciality_id").AsGuid().Nullable()
            .WithColumn("defence_date_time").AsDateTime().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.DissertationMeetingResultsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("dissertation_meeting_id").AsGuid().NotNullable().Unique()
            .WithColumn("positive_votes").AsInt32().NotNullable()
            .WithColumn("negative_votes").AsInt32().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.DissertationMeetingDocumentsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("document_name").AsString().NotNullable()
            .WithColumn("file_name").AsString().NotNullable()
            .WithColumn("file_content").AsBinary().NotNullable()
            .WithColumn("dissertation_meeting_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.MeetingMembersTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("council_member_id").AsGuid().NotNullable()
            .WithColumn("dissertation_meeting_id").AsGuid().NotNullable()
            .WithColumn("presence_status").AsInt32().NotNullable()
            .WithColumn("participation_status").AsInt32().NotNullable()
            .WithColumn("meeting_member_role_id").AsGuid().Nullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.MeetingMemberRolesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        // Foreign keys
        Create.ForeignKey("FK_council_council_specialities")
            .FromTable(DatabaseConstants.CouncilSpecialitiesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("council_id")
            .ToTable(DatabaseConstants.CouncilsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_speciality_science_branch_council_specialities")
            .FromTable(DatabaseConstants.CouncilSpecialitiesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("speciality_science_branch_id")
            .ToTable(DatabaseConstants.SpecialityScienceBranchesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_council_member_expert")
            .FromTable(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("expert_id")
            .ToTable(DatabaseConstants.ExpertsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_council_member_role")
            .FromTable(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("council_member_role_id")
            .ToTable(DatabaseConstants.CouncilMemberRolesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.SetNull);

        Create.ForeignKey("FK_council_member_council")
            .FromTable(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("council_id")
            .ToTable(DatabaseConstants.CouncilsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.SetNull);

        Create.ForeignKey("FK_dissertation_meeting_applicant")
            .FromTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("applicant_id")
            .ToTable(DatabaseConstants.ApplicantsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.SetNull);

        Create.ForeignKey("FK_dissertation_meeting_council_speciality")
            .FromTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("council_speciality_id")
            .ToTable(DatabaseConstants.CouncilSpecialitiesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.SetNull);

        Create.ForeignKey("FK_meeting_member_council_member")
            .FromTable(DatabaseConstants.MeetingMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("council_member_id")
            .ToTable(DatabaseConstants.CouncilMembersTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_meeting_member_dissertation_meeting")
            .FromTable(DatabaseConstants.MeetingMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("dissertation_meeting_id")
            .ToTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_meeting_member_role")
            .FromTable(DatabaseConstants.MeetingMembersTable).InSchema(DatabaseConstants.Schema).ForeignColumn("meeting_member_role_id")
            .ToTable(DatabaseConstants.MeetingMemberRolesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.SetNull);

        Create.ForeignKey("FK_dissertation_meeting_documents")
            .FromTable(DatabaseConstants.DissertationMeetingDocumentsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("dissertation_meeting_id")
            .ToTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_dissertation_meeting_result")
            .FromTable(DatabaseConstants.DissertationMeetingResultsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("dissertation_meeting_id")
            .ToTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);
    }
}
