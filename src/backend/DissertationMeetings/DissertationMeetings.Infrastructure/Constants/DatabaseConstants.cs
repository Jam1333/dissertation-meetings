namespace DissertationMeetings.Infrastructure.Constants;

internal static class DatabaseConstants
{
    // Schemas
    public const string Schema = "meetings";

    // Tables
    public const string ScienceFieldsTable = "science_fields";
    public const string ScientificSpecialityGroupsTable = "scientific_speciality_groups";
    public const string ScientificSpecialitiesTable = "scientific_specialities";
    public const string SpecialityScienceBranchesTable = "speciality_science_branches";
    public const string ScienceBranchesTable = "science_branches";

    public const string ExpertVoiceSamplesTable = "expert_voice_samples";
    public const string ResearcherVoiceSamplesTable = "researcher_voice_samples";

    public const string ResearchersTable = "researchers";
    public const string ApplicantsTable = "applicants";
    public const string ApplicantDocumentsTable = "applicant_documents";
    public const string ExpertsTable = "experts";

    public const string DissertationMeetingsTable = "dissertation_meetings";
    public const string DissertationMeetingResultsTable = "dissertation_meeting_results";
    public const string DissertationMeetingDocumentsTable = "dissertation_meeting_documents";
    public const string MeetingMembersTable = "meeting_members";
    public const string MeetingMemberRolesTable = "meeting_member_roles";

    public const string CouncilsTable = "councils";
    public const string CouncilSpecialitiesTable = "council_specialities";
    public const string CouncilMembersTable = "council_members";
    public const string CouncilMemberRolesTable = "council_member_roles";

    public const string TranscriptJobsTable = "transcript_jobs";
}
