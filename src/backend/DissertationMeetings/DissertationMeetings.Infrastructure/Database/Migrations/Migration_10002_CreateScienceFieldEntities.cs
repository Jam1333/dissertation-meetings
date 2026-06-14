using DissertationMeetings.Infrastructure.Constants;
using FluentMigrator;
using System.Data;

namespace DissertationMeetings.Infrastructure.Database.Migrations;

[Migration(10002)]
public sealed class CreateScienceFieldEntities : Migration
{
    public override void Down()
    {
        Delete.Table(DatabaseConstants.ScienceFieldsTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.ScientificSpecialityGroupsTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.ScientificSpecialitiesTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.ScienceBranchesTable).InSchema(DatabaseConstants.Schema);

        Delete.Table(DatabaseConstants.SpecialityScienceBranchesTable).InSchema(DatabaseConstants.Schema);
    }

    public override void Up()
    {
        // Tables
        Create.Table(DatabaseConstants.ScienceFieldsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("cipher").AsString().NotNullable().Unique()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ScientificSpecialityGroupsTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("cipher").AsString().NotNullable().Unique()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("science_field_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ScientificSpecialitiesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("cipher").AsString().NotNullable().Unique()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("scientific_specialities_group_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.ScienceBranchesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("name").AsString().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table(DatabaseConstants.SpecialityScienceBranchesTable).InSchema(DatabaseConstants.Schema)
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("science_branch_id").AsGuid().NotNullable()
            .WithColumn("scientific_speciality_id").AsGuid().NotNullable()
            .WithColumn("created_on_utc").AsDateTime().NotNullable()
            .WithColumn("irrelevant").AsBoolean().NotNullable().WithDefaultValue(false);

        // Foreign keys
        Create.ForeignKey("FK_science_field_scientific_speciality_groups")
            .FromTable(DatabaseConstants.ScientificSpecialityGroupsTable).InSchema(DatabaseConstants.Schema).ForeignColumn("science_field_id")
            .ToTable(DatabaseConstants.ScienceFieldsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_scientific_speciality_group_scientific_specialities")
            .FromTable(DatabaseConstants.ScientificSpecialitiesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("scientific_specialities_group_id")
            .ToTable(DatabaseConstants.ScientificSpecialityGroupsTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_speciality_science_branch_science_branch")
            .FromTable(DatabaseConstants.SpecialityScienceBranchesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("science_branch_id")
            .ToTable(DatabaseConstants.ScienceBranchesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);

        Create.ForeignKey("FK_speciality_science_branch_scientific_speciality")
            .FromTable(DatabaseConstants.SpecialityScienceBranchesTable).InSchema(DatabaseConstants.Schema).ForeignColumn("scientific_speciality_id")
            .ToTable(DatabaseConstants.ScientificSpecialitiesTable).InSchema(DatabaseConstants.Schema).PrimaryColumn("id")
            .OnDelete(Rule.Cascade);
    }
}
