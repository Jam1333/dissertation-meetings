using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10007)]
public sealed class Migration_10007_CreateTranscriptJobDebugColumn : Migration
{
    public override void Down()
    {
        Delete
            .Column("transcript_debug_file_name")
            .FromTable(DatabaseConstants.TranscriptJobsTable)
            .InSchema(DatabaseConstants.Schema);

        Delete
            .Column("transcript_debug_file_content")
            .FromTable(DatabaseConstants.TranscriptJobsTable)
            .InSchema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        Alter.Table(DatabaseConstants.TranscriptJobsTable).InSchema(DatabaseConstants.Schema)
            .AddColumn("transcript_debug_file_name").AsString().Nullable()
            .AddColumn("transcript_debug_file_content").AsBinary().Nullable();
    }
}
