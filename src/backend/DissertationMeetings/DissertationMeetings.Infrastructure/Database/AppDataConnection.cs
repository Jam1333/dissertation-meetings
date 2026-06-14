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
using DissertationMeetings.Infrastructure.Database.Schemas;
using LinqToDB;
using LinqToDB.Data;

namespace DissertationMeetings.Infrastructure.Database;

public sealed class AppDataConnection : DataConnection
{
    public ITable<ScienceField> ScienceFields => this.GetTable<ScienceField>();
    public ITable<ScientificSpecialitiesGroup> ScientificSpecialitiesGroups => this.GetTable<ScientificSpecialitiesGroup>();
    public ITable<ScientificSpeciality> ScientificSpecialities => this.GetTable<ScientificSpeciality>();
    public ITable<SpecialityScienceBranch> SpecialityScienceBranches => this.GetTable<SpecialityScienceBranch>();
    public ITable<ScienceBranch> ScienceBranches => this.GetTable<ScienceBranch>();

    public ITable<Researcher> Researchers => this.GetTable<Researcher>();
    public ITable<Applicant> Applicants => this.GetTable<Applicant>();
    public ITable<ApplicantDocument> ApplicantDocuments => this.GetTable<ApplicantDocument>();
    public ITable<Expert> Experts => this.GetTable<Expert>();

    public ITable<ResearcherVoiceSample> ResearcherVoiceSamples => this.GetTable<ResearcherVoiceSample>();
    public ITable<ExpertVoiceSample> ExpertVoiceSamples => this.GetTable<ExpertVoiceSample>();

    public ITable<Council> Councils => this.GetTable<Council>();
    public ITable<CouncilSpeciality> CouncilSpecialities => this.GetTable<CouncilSpeciality>();
    public ITable<CouncilMember> CouncilMembers => this.GetTable<CouncilMember>();
    public ITable<CouncilMemberRole> CouncilMemberRoles => this.GetTable<CouncilMemberRole>();

    public ITable<DissertationMeeting> DissertationMeetings => this.GetTable<DissertationMeeting>();
    public ITable<DissertationMeetingDocument> DissertationMeetingDocuments => this.GetTable<DissertationMeetingDocument>();
    public ITable<DissertationMeetingResult> DissertationMeetingResults => this.GetTable<DissertationMeetingResult>();
    public ITable<MeetingMember> MeetingMembers => this.GetTable<MeetingMember>();
    public ITable<MeetingMemberRole> MeetingMemberRoles => this.GetTable<MeetingMemberRole>();

    public ITable<TranscriptJob> TranscriptJobs => this.GetTable<TranscriptJob>();

    public AppDataConnection(DataOptions<AppDataConnection> options)
        : base(options.Options)
    {
        AddMappingSchema(new MeetingsMappingSchema());
    }
}
