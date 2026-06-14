using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10001)]
public sealed class CreateMeetingsSchema : Migration
{
    public override void Down()
    {
        Delete.Schema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        Create.Schema(DatabaseConstants.Schema);
    }
}
