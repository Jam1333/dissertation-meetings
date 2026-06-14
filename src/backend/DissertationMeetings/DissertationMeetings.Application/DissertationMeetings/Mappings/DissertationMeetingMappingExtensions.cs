using DissertationMeetings.Application.Applicants.Mappings;
using DissertationMeetings.Application.CouncilSpecialities.Mappings;
using DissertationMeetings.Application.DissertationMeetingDocuments.Mappings;
using DissertationMeetings.Application.DissertationMeetingResults.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Application.MeetingMembers.Mappings;
using DissertationMeetings.Domain.Entities.DissertationMeetings;

namespace DissertationMeetings.Application.DissertationMeetings.Mappings;

internal static class DissertationMeetingMappingExtensions
{
    public static DissertationMeetingResponse MapToResponse(this DissertationMeeting dissertationMeeting)
    {
        return new DissertationMeetingResponse(
            dissertationMeeting.Id,
            dissertationMeeting.Topic,
            dissertationMeeting.DissertationType,
            dissertationMeeting.DefencePlace,
            dissertationMeeting.ApplicantId,
            dissertationMeeting.Applicant?.MapToResponse(),
            dissertationMeeting.CouncilSpecialityId,
            dissertationMeeting.CouncilSpeciality?.MapToResponse(),
            dissertationMeeting.DefenceDateTime,
            dissertationMeeting.MeetingMembers.Select(mm => mm.MapToResponse()),
            dissertationMeeting.DissertationMeetingDocuments.Select(dmd => dmd.MapToResponse()),
            dissertationMeeting.DissertationMeetingResult?.MapToResponse(),
            dissertationMeeting.CreatedOnUtc,
            dissertationMeeting.Irrelevant);
    }
}
