using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;
using LinqToDB.Tools;
using System.Data;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10003)]
public sealed class CreateMeetingActors : Migration
{
    public override void Down()
    {
        Delete.Table(DatabaseConstants.ResearchersTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.ApplicantsTable).InSchema(DatabaseConstants.Schema);
        Delete.Table(DatabaseConstants.ApplicantDocumentsTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.ExpertsTable).InSchema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        // Tables
        Create.Table(DatabaseConstants.ResearcherVoiceSamplesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("file_name").AsString().NotNullable()
            .WithColumn("file_content").AsBinary().NotNullable()
            .WithColumn("researcher_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ExpertVoiceSamplesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("file_name").AsString().NotNullable()
            .WithColumn("file_content").AsBinary().NotNullable()
            .WithColumn("expert_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ResearchersTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("surname").AsString().NotNullable()
            .WithColumn("patronymic").AsString().NotNullable()
            .WithColumn("phone_number").AsString().Nullable()
            .WithColumn("address").AsString().Nullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ApplicantsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("degree").AsString().NotNullable()
            .WithColumn("researcher_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ApplicantDocumentsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("document_name").AsString().NotNullable()
            .WithColumn("file_name").AsString().NotNullable()
            .WithColumn("file_content").AsBinary().NotNullable()
            .WithColumn("applicant_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ExpertsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("surname").AsString().NotNullable()
            .WithColumn("patronymic").AsString().NotNullable()
            .WithColumn("degree").AsString().Nullable()
            .WithColumn("phone_number").AsString().Nullable()
            .WithColumn("address").AsString().Nullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        // Foreign keys
        Create.ForeignKey("FK_researcher_applicants")
            .FromTable(DatabaseConstants.ApplicantsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("researcher_id")
            .ToTable(DatabaseConstants.ResearchersTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_applicant_documents")
            .FromTable(DatabaseConstants.ApplicantDocumentsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("applicant_id")
            .ToTable(DatabaseConstants.ApplicantsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_researcher_voice_sample")
            .FromTable(DatabaseConstants.ResearcherVoiceSamplesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("researcher_id")
            .ToTable(DatabaseConstants.ResearchersTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_expert_voice_sample")
            .FromTable(DatabaseConstants.ExpertVoiceSamplesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("expert_id")
            .ToTable(DatabaseConstants.ExpertsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);
    }
}
