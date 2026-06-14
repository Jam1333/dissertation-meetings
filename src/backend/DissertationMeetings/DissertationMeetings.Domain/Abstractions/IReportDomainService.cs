using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.DissertationMeetings;

namespace DissertationMeetings.Domain.Abstractions;

public interface IReportDomainService
{
    public Dictionary<CouncilMember, int> GetAbsencesCount(
        IEnumerable<CouncilMember> councilMembers, 
        IEnumerable<DissertationMeeting> dissertationMeetings);
    public Dictionary<int, List<DissertationMeeting>> AggregateDissertationMeetingsByMonth(
        IEnumerable<DissertationMeeting> dissertationMeetings);
}
