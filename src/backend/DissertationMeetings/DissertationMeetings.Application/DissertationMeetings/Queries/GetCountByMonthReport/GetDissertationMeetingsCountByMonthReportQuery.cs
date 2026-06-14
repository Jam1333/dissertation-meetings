using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetCountByMonthReport;

public record GetDissertationMeetingsCountByMonthReportQuery(
    Guid? CouncilId,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    bool IgnoreIrrelevant) : IQuery<Result<FileResponse>>;
