using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.DissertationMeetings.Models;

namespace DissertationMeetings.Application.Abstractions.Reports;

public record DissertationMeetingsCountByMonthReportData(
    Guid? CouncilId,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    bool IgnoreIrrelevant,
    CouncilResponse? Council,
    Dictionary<int, IEnumerable<DissertationMeetingResponse>> DissertationMeetingsByMonth);
