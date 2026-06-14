using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Infrastructure.Constants;
using LinqToDB.Mapping;

namespace DissertationMeetings.Infrastructure.Database.Schemas;

public sealed class MeetingsMappingSchema : MappingSchema
{
    public MeetingsMappingSchema()
    {
        var builder = new FluentMappingBuilder(this);

        builder.Entity<ScienceField>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ScienceFieldsTable)
            .Property(sf => sf.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(sf => sf.Cipher).HasColumnName("cipher").IsNotNull()
            .Property(sf => sf.Name).HasColumnName("name").IsNotNull()
            .Property(sf => sf.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(sf => sf.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(sf => sf.ScientificSpecialitiesGroups).IsNotColumn()
            .Association(
                sf => sf.ScientificSpecialitiesGroups,
                sf => sf.Id,
                ssg => ssg.ScienceFieldId
            );

        builder.Entity<ScientificSpecialitiesGroup>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ScientificSpecialityGroupsTable)
            .Property(sg => sg.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(sg => sg.Cipher).HasColumnName("cipher").IsNotNull()
            .Property(sg => sg.Name).HasColumnName("name").IsNotNull()
            .Property(sg=> sg.ScienceFieldId).HasColumnName("science_field_id").IsNotNull()
            .Property(sg => sg.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(sg => sg.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(sg => sg.ScienceField).IsNotColumn()
            .Property(sg => sg.ScientificSpecialities).IsNotColumn()
            .Association(
                sg => sg.ScientificSpecialities,
                sg => sg.Id,
                sp => sp.ScientificSpecialitiesGroupId
            )
            .Association(
                sg => sg.ScienceField,
                sg => sg.ScienceFieldId,
                sf => sf.Id
            );

        builder.Entity<ScientificSpeciality>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ScientificSpecialitiesTable)
            .Property(ss => ss.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(ss => ss.Cipher).HasColumnName("cipher").IsNotNull()
            .Property(ss => ss.Name).HasColumnName("name").IsNotNull()
            .Property(ss => ss.ScientificSpecialitiesGroupId).HasColumnName("scientific_specialities_group_id").IsNotNull()
            .Property(ss => ss.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(ss => ss.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(ss => ss.ScientificSpecialitiesGroup).IsNotColumn()
            .Property(ss => ss.SpecialityScienceBranches).IsNotColumn()
            .Association(
                ss => ss.SpecialityScienceBranches,
                ss => ss.Id,
                sb => sb.ScientificSpecialityId
            )
            .Association(
                ss => ss.ScientificSpecialitiesGroup,
                ss => ss.ScientificSpecialitiesGroupId,
                sg => sg.Id
            );

        builder.Entity<ScienceBranch>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ScienceBranchesTable)
            .Property(sb => sb.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(sb => sb.Name).HasColumnName("name").IsNotNull()
            .Property(sb => sb.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(sb => sb.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(sb => sb.SpecialityScienceBranches).IsNotColumn()
            .Association(
                sb => sb.SpecialityScienceBranches,
                sb => sb.Id,
                ssb => ssb.ScienceBranchId
            );

        builder.Entity<SpecialityScienceBranch>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.SpecialityScienceBranchesTable)
            .Property(ssb => ssb.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(ssb => ssb.ScientificSpecialityId).HasColumnName("scientific_speciality_id")
            .Property(ssb => ssb.ScienceBranchId).HasColumnName("science_branch_id")
            .Property(ssb => ssb.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(ssb => ssb.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(ssb => ssb.ScienceBranch).IsNotColumn()
            .Property(ssb => ssb.ScientificSpeciality).IsNotColumn()
            .Association(
                ssb => ssb.ScientificSpeciality,
                ssb => ssb.ScientificSpecialityId,
                ss => ss.Id
            )
            .Association(
                ssb => ssb.ScienceBranch,
                ssb => ssb.ScienceBranchId,
                sb => sb.Id
            );

        builder.Entity<ExpertVoiceSample>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ExpertVoiceSamplesTable)
            .Property(vs => vs.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(vs => vs.FileName).HasColumnName("file_name").IsNotNull()
            .Property(vs => vs.FileContent).HasColumnName("file_content").IsNotNull()
            .Property(vs => vs.ExpertId).HasColumnName("expert_id").IsNotNull()
            .Property(vs => vs.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(vs => vs.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(vs => vs.Expert).IsNotColumn()
            .Association(
                vs => vs.Expert,
                vs => vs.ExpertId,
                e => e.Id
            );

        builder.Entity<ResearcherVoiceSample>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ResearcherVoiceSamplesTable)
            .Property(vs => vs.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(vs => vs.FileName).HasColumnName("file_name").IsNotNull()
            .Property(vs => vs.FileContent).HasColumnName("file_content").IsNotNull()
            .Property(vs => vs.ResearcherId).HasColumnName("researcher_id").IsNotNull()
            .Property(vs => vs.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(vs => vs.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(vs => vs.Researcher).IsNotColumn()
            .Association(
                vs => vs.Researcher,
                vs => vs.ResearcherId,
                r => r.Id
            );

        builder.Entity<Researcher>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ResearchersTable)
            .Property(r => r.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(r => r.Name).HasColumnName("name").IsNotNull()
            .Property(r => r.Surname).HasColumnName("surname").IsNotNull()
            .Property(r => r.Patronymic).HasColumnName("patronymic").IsNotNull()
            .Property(r => r.PhoneNumber).HasColumnName("phone_number").IsNullable()
            .Property(r => r.Address).HasColumnName("address").IsNullable()
            .Property(r => r.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(r => r.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(r => r.Applicants).IsNotColumn()
            .Property(r => r.ResearcherVoiceSamples).IsNotColumn()
            .Association(
                r => r.Applicants,
                r => r.Id,
                a => a.Researcher
            )
            .Association(
                r => r.ResearcherVoiceSamples,
                r => r.Id,
                vs => vs.ResearcherId
            );

        builder.Entity<Applicant>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ApplicantsTable)
            .Property(a => a.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(a => a.Degree).HasColumnName("degree").IsNotNull()
            .Property(a => a.ResearcherId).HasColumnName("researcher_id").IsNotNull()
            .Property(a => a.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(a => a.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(a => a.DissertationMeetings).IsNotColumn()
            .Property(a => a.Researcher).IsNotColumn()
            .Property(a => a.ApplicantDocuments).IsNotColumn()
            .Association(
                a => a.DissertationMeetings,
                a => a.Id,
                dm => dm.ApplicantId
            )
            .Association(
                a => a.Researcher,
                a => a.ResearcherId,
                r => r.Id
            )
            .Association(
                a => a.ApplicantDocuments,
                a => a.Id,
                ad => ad.ApplicantId
            );

        builder.Entity<ApplicantDocument>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ApplicantDocumentsTable)
            .Property(ad => ad.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(ad => ad.DocumentName).HasColumnName("document_name").IsNotNull()
            .Property(ad => ad.FileName).HasColumnName("file_name").IsNotNull()
            .Property(ad => ad.FileContent).HasColumnName("file_content").IsNotNull()
            .Property(ad => ad.ApplicantId).HasColumnName("applicant_id").IsNotNull()
            .Property(ad => ad.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(ad => ad.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(ad => ad.Applicant).IsNotColumn()
            .Association(
                ad => ad.Applicant,
                ad => ad.ApplicantId,
                a => a.Id
            );

        builder.Entity<Expert>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.ExpertsTable)
            .Property(e => e.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(e => e.Name).HasColumnName("name").IsNotNull()
            .Property(e => e.Surname).HasColumnName("surname").IsNotNull()
            .Property(e => e.Patronymic).HasColumnName("patronymic").IsNotNull()
            .Property(e => e.Degree).HasColumnName("degree").IsNullable()
            .Property(e => e.PhoneNumber).HasColumnName("phone_number").IsNullable()
            .Property(e => e.Address).HasColumnName("address").IsNullable()
            .Property(e => e.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(e => e.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(e => e.CouncilMembers).IsNotColumn()
            .Property(e => e.ExpertVoiceSamples).IsNotColumn()
            .Association(
                e => e.CouncilMembers,
                e => e.Id,
                cm => cm.ExpertId
            )
            .Association(
                e => e.ExpertVoiceSamples,
                e => e.Id,
                vs => vs.ExpertId
            );

        builder.Entity<Council>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.CouncilsTable)
            .Property(c => c.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(c => c.Cipher).HasColumnName("cipher").IsNotNull()
            .Property(c => c.Name).HasColumnName("name").IsNotNull()
            .Property(c => c.Address).HasColumnName("address").IsNullable()
            .Property(c => c.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(c => c.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(c => c.CouncilMembers).IsNotColumn()
            .Property(c => c.CouncilSpecialities).IsNotColumn()
            .Association(
                c => c.CouncilMembers,
                c => c.Id,
                cm => cm.CouncilId
            )
            .Association(
                c => c.CouncilSpecialities,
                c => c.Id,
                cs => cs.CouncilId
            );

        builder.Entity<CouncilSpeciality>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.CouncilSpecialitiesTable)
            .Property(cs => cs.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(cs => cs.CouncilId).HasColumnName("council_id").IsNotNull()
            .Property(cs => cs.SpecialityScienceBranchId).HasColumnName("speciality_science_branch_id").IsNotNull()
            .Property(cs => cs.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(cs => cs.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(cs => cs.Council).IsNotColumn()
            .Property(cs => cs.SpecialityScienceBranch).IsNotColumn()
            .Association(
                cs => cs.Council,
                cs => cs.CouncilId,
                c => c.Id
            )
            .Association(
                cs => cs.SpecialityScienceBranch,
                cs => cs.SpecialityScienceBranchId,
                ssb => ssb.Id
            );

        builder.Entity<CouncilMemberRole>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.CouncilMemberRolesTable)
            .Property(cmr => cmr.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(cmr => cmr.Name).HasColumnName("name").IsNotNull()
            .Property(cmr => cmr.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(cmr => cmr.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(cmr => cmr.CouncilMembers).IsNotColumn()
            .Association(
                cmr => cmr.CouncilMembers,
                cmr => cmr.Id,
                cm => cm.CouncilMemberRoleId
            );

        builder.Entity<CouncilMember>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.CouncilMembersTable)
            .Property(cm => cm.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(cm => cm.ExpertId).HasColumnName("expert_id").IsNotNull()
            .Property(cm => cm.CouncilId).HasColumnName("council_id").IsNotNull()
            .Property(cm => cm.CouncilMemberRoleId).HasColumnName("council_member_role_id").IsNotNull()
            .Property(cm => cm.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(cm => cm.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(cm => cm.Expert).IsNotColumn()
            .Property(cm => cm.Council).IsNotColumn()
            .Property(cm => cm.CouncilMemberRole).IsNotColumn()
            .Property(cm => cm.MeetingMembers).IsNotColumn()
            .Association(
                cm => cm.Expert,
                cm => cm.ExpertId,
                e => e.Id
            )
            .Association(
                cm => cm.Council,
                cm => cm.CouncilId,
                c => c.Id
            )
            .Association(
                cm => cm.CouncilMemberRole,
                cm => cm.CouncilMemberRoleId,
                cmr => cmr.Id
            )
            .Association(
                cm => cm.MeetingMembers,
                cm => cm.Id,
                mm => mm.CouncilMemberId
            );

        builder.Entity<DissertationMeeting>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.DissertationMeetingsTable)
            .Property(dm => dm.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(dm => dm.Topic).HasColumnName("topic").IsNotNull()
            .Property(dm => dm.DissertationType).HasColumnName("dissertation_type").IsNotNull()
            .Property(dm => dm.DefencePlace).HasColumnName("defence_place").IsNotNull()
            .Property(dm => dm.ApplicantId).HasColumnName("applicant_id").IsNullable()
            .Property(dm => dm.CouncilSpecialityId).HasColumnName("council_speciality_id").IsNullable()
            .Property(dm => dm.DefenceDateTime).HasColumnName("defence_date_time").IsNotNull()
            .Property(dm => dm.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(dm => dm.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(dm => dm.Applicant).IsNotColumn()
            .Property(dm => dm.CouncilSpeciality).IsNotColumn()
            .Property(dm => dm.DissertationMeetingResult).IsNotColumn()
            .Property(dm => dm.MeetingMembers).IsNotColumn()
            .Property(dm => dm.DissertationMeetingDocuments).IsNotColumn()
            .Association(
                dm => dm.MeetingMembers,
                dm => dm.Id,
                mm => mm.DissertationMeetingId
            )
            .Association(
                dm => dm.Applicant,
                dm => dm.ApplicantId,
                a => a.Id
            )
            .Association(
                dm => dm.CouncilSpeciality,
                dm => dm.CouncilSpecialityId,
                cs => cs.Id
            ).Association(
                dm => dm.DissertationMeetingResult,
                dm => dm.Id,
                dmr => dmr.DissertationMeetingId
            )
            .Association(
                dm => dm.DissertationMeetingDocuments,
                dm => dm.Id,
                dmd => dmd.DissertationMeetingId
            );

        builder.Entity<DissertationMeetingDocument>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.DissertationMeetingDocumentsTable)
            .Property(dmd => dmd.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(dmd => dmd.DocumentName).HasColumnName("document_name").IsNotNull()
            .Property(dmd => dmd.FileName).HasColumnName("file_name").IsNotNull()
            .Property(dmd => dmd.FileContent).HasColumnName("file_content").IsNotNull()
            .Property(dmd => dmd.DissertationMeetingId).HasColumnName("dissertation_meeting_id").IsNotNull()
            .Property(dmd => dmd.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(dmd => dmd.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(dmd => dmd.DissertationMeeting).IsNotColumn()
            .Association(
                dmd => dmd.DissertationMeeting,
                dmd => dmd.DissertationMeetingId,
                dm => dm.Id
            );

        builder.Entity<DissertationMeetingResult>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.DissertationMeetingResultsTable)
            .Property(dmr => dmr.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(dmr => dmr.DissertationMeetingId).HasColumnName("dissertation_meeting_id").IsNotNull()
            .Property(dmr => dmr.PositiveVotes).HasColumnName("positive_votes").IsNotNull()
            .Property(dmr => dmr.NegativeVotes).HasColumnName("negative_votes").IsNotNull()
            .Property(dmr => dmr.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(dmr => dmr.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(dmr => dmr.DissertationMeeting).IsNotColumn()
            .Association(
                dmr => dmr.DissertationMeeting,
                dmr => dmr.DissertationMeetingId,
                dm => dm.Id
            );

        builder.Entity<MeetingMember>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.MeetingMembersTable)
            .Property(mm => mm.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(mm => mm.CouncilMemberId).HasColumnName("council_member_id").IsNotNull()
            .Property(mm => mm.DissertationMeetingId).HasColumnName("dissertation_meeting_id").IsNotNull()
            .Property(mm => mm.PresenceStatus).HasColumnName("presence_status").IsNotNull()
            .Property(mm => mm.ParticipationStatus).HasColumnName("participation_status").IsNotNull()
            .Property(mm => mm.MeetingMemberRoleId).HasColumnName("meeting_member_role_id").IsNullable()
            .Property(mm => mm.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(mm => mm.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(mm => mm.CouncilMember).IsNotColumn()
            .Property(mm => mm.DissertationMeeting).IsNotColumn()
            .Property(mm => mm.MeetingMemberRole).IsNotColumn()
            .Association(
                mm => mm.CouncilMember,
                mm => mm.CouncilMemberId,
                cm => cm.Id
            )
            .Association(
                mm => mm.DissertationMeeting,
                mm => mm.DissertationMeetingId,
                dm => dm.Id
            )
            .Association(
                mm => mm.MeetingMemberRole,
                mm => mm.MeetingMemberRoleId,
                mmr => mmr.Id
            );

        builder.Entity<MeetingMemberRole>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.MeetingMemberRolesTable)
            .Property(mmr => mmr.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(mmr => mmr.Name).HasColumnName("name").IsNotNull()
            .Property(mmr => mmr.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(mmr => mmr.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(mmr => mmr.MeetingMembers).IsNotColumn()
            .Association(
                mmr => mmr.MeetingMembers,
                mmr => mmr.Id,
                mm => mm.MeetingMemberRoleId
            );

        builder.Entity<TranscriptJob>()
            .HasSchemaName(DatabaseConstants.Schema)
            .HasTableName(DatabaseConstants.TranscriptJobsTable)
            .Property(tj => tj.Id).HasColumnName("id").IsNotNull().IsPrimaryKey()
            .Property(tj => tj.AudioFileName).HasColumnName("audio_file_name").IsNotNull()
            .Property(tj => tj.AudioFileContent).HasColumnName("audio_file_content").IsNotNull()
            .Property(tj => tj.TranscriptFileName).HasColumnName("transcript_file_name").IsNullable()
            .Property(tj => tj.TranscriptFileContent).HasColumnName("transcript_file_content").IsNullable()
            .Property(tj => tj.TranscriptDebugFileName).HasColumnName("transcript_debug_file_name").IsNullable()
            .Property(tj => tj.TranscriptDebugFileContent).HasColumnName("transcript_debug_file_content").IsNullable()
            .Property(tj => tj.WithTextUpgrade).HasColumnName("with_text_upgrade").IsNotNull()
            .Property(tj => tj.WithSpeakerAssignation).HasColumnName("with_speaker_assignation").IsNotNull()
            .Property(tj => tj.DissertationMeetingId).HasColumnName("dissertation_meeting_id").IsNotNull()
            .Property(tj => tj.Status).HasColumnName("status").IsNotNull()
            .Property(tj => tj.ErrorMessage).HasColumnName("error_message").IsNullable()
            .Property(tj => tj.CreatedOnUtc).HasColumnName("created_on_utc").IsNotNull()
            .Property(tj => tj.Irrelevant).HasColumnName("irrelevant").IsNotNull()
            .Property(tj => tj.DissertationMeeting).IsNotColumn()
            .Association(
                tj => tj.DissertationMeeting,
                tj => tj.DissertationMeetingId,
                dm => dm.Id
            );

        builder.Build();
    }
}
