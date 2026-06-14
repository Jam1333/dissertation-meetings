using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetAbsentReport;

public record GetCouncilAbsentReportQuery(
    Guid CouncilId,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    bool IgnoreIrrelevant) : IQuery<Result<FileResponse>>;
