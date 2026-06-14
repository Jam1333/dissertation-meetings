using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMembers.Mappings;
using DissertationMeetings.Application.MeetingMemberRoles.Mappings;
using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using System.Linq;

namespace DissertationMeetings.Application.MeetingMembers.Mappings;

internal static class MeetingMemberMappingExtensions
{
    public static MeetingMemberResponse MapToResponse(this MeetingMember meetingMember)
    {
        return new MeetingMemberResponse(
            meetingMember.Id,
            meetingMember.CouncilMemberId,
            meetingMember.CouncilMember?.MapToResponse(),
            meetingMember.DissertationMeetingId,
            meetingMember.PresenceStatus.ToString(),
            meetingMember.ParticipationStatus.ToString(),
            meetingMember.MeetingMemberRoleId,
            meetingMember.MeetingMemberRole?.MapToResponse(),
            meetingMember.CreatedOnUtc,
            meetingMember.Irrelevant);
    }

    public static IEnumerable<FileResponse> MapToVoiceSampleFileResponses(this MeetingMember meetingMember)
    {
        Expert? expert = meetingMember.CouncilMember?.Expert;

        if (expert is null)
        {
            return [];
        }

        return expert.ExpertVoiceSamples.Select(
            evs => new FileResponse(
                $"{expert.GetFullName()} ({meetingMember.MeetingMemberRole?.Name ?? "..."}){Path.GetExtension(evs.FileName)}",
                evs.FileContent));
    }

    public static Speaker MapToSpeaker(this MeetingMember meetingMember)
    {
        return new Speaker(
            meetingMember.CouncilMember.Expert.GetFullName(),
            meetingMember.MeetingMemberRole.Name);
    }
}
