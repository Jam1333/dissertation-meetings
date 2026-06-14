using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Application.MeetingMembers.Models;


namespace DissertationMeetings.Application.DissertationMeetings.Models;

public record DissertationMeetingResponse(
    Guid Id, 
    string Topic, 
    string DissertationType, 
    string DefencePlace, 
    Guid? ApplicantId, 
    ApplicantResponse? Applicant,
    Guid? CouncilSpecialityId,
    CouncilSpecialityResponse? CouncilSpeciality,
    DateTime DefenceDateTime,
    IEnumerable<MeetingMemberResponse> MeetingMembers,
    IEnumerable<DissertationMeetingDocumentResponse> DissertationMeetingDocuments,
    DissertationMeetingResultResponse? DissertationMeetingResult,
    DateTime CreatedOnUtc,
    bool Irrelevant);
