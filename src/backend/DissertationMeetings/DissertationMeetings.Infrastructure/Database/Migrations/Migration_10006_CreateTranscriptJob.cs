using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;
using System.Data;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10006)]
public sealed class Migration_10006_CreateTranscriptJob : Migration
{
    public override void Down()
    {
        Delete.Table(DatabaseConstants.TranscriptJobsTable).InSchema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        // Tables
        Create.Table(DatabaseConstants.TranscriptJobsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("audio_file_name").AsString().NotNullable()
            .WithColumn("audio_file_content").AsBinary().NotNullable()
            .WithColumn("transcript_file_name").AsString().Nullable()
            .WithColumn("transcript_file_content").AsBinary().Nullable()
            .WithColumn("with_text_upgrade").AsBoolean().NotNullable()
            .WithColumn("with_speaker_assignation").AsBoolean().NotNullable()
            .WithColumn("dissertation_meeting_id").AsGuid().NotNullable()
            .WithColumn("status").AsInt32().NotNullable()
            .WithColumn("error_message").AsString().Nullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        // Foreign keys
        Create.ForeignKey("FK_dissertation_meeting_transcript_jobs")
            .FromTable(DatabaseConstants.TranscriptJobsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("dissertation_meeting_id")
            .ToTable(DatabaseConstants.DissertationMeetingsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);
    }
}
