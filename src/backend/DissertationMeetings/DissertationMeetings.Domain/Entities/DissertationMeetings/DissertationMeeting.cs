using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public sealed class DissertationMeeting : Entity
{
    public string Topic { get; private set; }
    public string DissertationType { get; private set; }
    public string DefencePlace { get; private set; }
    public Guid? ApplicantId { get; private set; }
    public Applicant Applicant { get; set; } = null!;
    public Guid? CouncilSpecialityId { get; private set; }
    public CouncilSpeciality CouncilSpeciality { get; set; } = null!;
    public DateTime DefenceDateTime { get; private set; }
    public IEnumerable<MeetingMember> MeetingMembers { get; set; } = [];
    public IEnumerable<DissertationMeetingDocument> DissertationMeetingDocuments { get; set; } = [];
    public IEnumerable<TranscriptJob> TranscriptJobs { get; set; } = [];
    public DissertationMeetingResult DissertationMeetingResult { get; set; } = null!;

    private DissertationMeeting() { }

    private DissertationMeeting(
        string topic, 
        string dissertationType, 
        string defencePlace, 
        Guid? applicantId, 
        Guid? councilSpecialityId, 
        DateTime defenceDateTime)
    {
        Topic = topic;
        DissertationType = dissertationType;
        DefencePlace = defencePlace;
        ApplicantId = applicantId;
        CouncilSpecialityId = councilSpecialityId;
        DefenceDateTime = defenceDateTime;
    }

    public static DissertationMeeting Create(
        string topic,
        string dissertationType,
        string defencePlace,
        Guid applicantId,
        Guid councilSpecialityId,
        DateTime defenceDateTime)
    {
        return new DissertationMeeting(
            topic,
            dissertationType,
            defencePlace,
            applicantId,
            councilSpecialityId,
            defenceDateTime);
    }

    public void UpdateInformation(
        string topic, 
        string dissertationType, 
        string defencePlace, 
        DateTime defenceDateTime)
    {
        Topic = topic;
        DissertationType = dissertationType;
        DefencePlace = defencePlace;
        DefenceDateTime = defenceDateTime;
    }
}
