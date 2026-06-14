using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.DissertationMeetings.Models;

namespace DissertationMeetings.Application.Abstractions.Reports;

public record AbsentReportData(
    Guid CouncilId,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    bool IgnoreIrrelevant,
    CouncilResponse Council,
    IEnumerable<DissertationMeetingResponse> DissertationMeetings,
    Dictionary<CouncilMemberResponse, int> AbsencesCount);
