using DissertationMeetings.Domain.Abstractions;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.MeetingMembers;

namespace DissertationMeetings.Domain.Services;

public sealed class ReportDomainService : IReportDomainService
{
    public Dictionary<int, List<DissertationMeeting>> AggregateDissertationMeetingsByMonth(
        IEnumerable<DissertationMeeting> dissertationMeetings)
    {
        var dict = new Dictionary<int, List<DissertationMeeting>>();

        for (int i = 1; i <= 12; i++)
        {
            dict[i] = [];
        }

        foreach (DissertationMeeting dissertationMeeting in dissertationMeetings)
        {
            dict[dissertationMeeting.DefenceDateTime.Month].Add(dissertationMeeting);
        }

        return dict;
    }

    public Dictionary<CouncilMember, int> GetAbsencesCount(
        IEnumerable<CouncilMember> councilMembers, 
        IEnumerable<DissertationMeeting> dissertationMeetings)
    {
        var dict = new Dictionary<CouncilMember, int>();

        foreach (CouncilMember councilMember in councilMembers)
        {
            dict[councilMember] = 0;
        }

        foreach (DissertationMeeting dissertationMeeting in dissertationMeetings)
        {
            foreach (CouncilMember councilMember in councilMembers)
            {
                if (!dissertationMeeting.MeetingMembers.Any(mm => 
                    mm.CouncilMemberId == councilMember.Id && 
                    (mm.ParticipationStatus == ParticipationStatus.Participated || mm.ParticipationStatus == ParticipationStatus.Unknown)))
                {
                    dict[councilMember]++;
                }
            }
        }

        return dict;
    }
}
