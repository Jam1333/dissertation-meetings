using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.Reports;
using DissertationMeetings.Application.DissertationMeetings.Queries.GetCountByMonthReport;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Razor.Templating.Core;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public class GetDissertationMeetingsCountByMonthReportRequest
{
    [FromQuery]
    public Guid? CouncilId { get; init; }
    [FromQuery]
    public DateTime? StartDateTime { get; init; }
    [FromQuery]
    public DateTime? EndDateTime { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetDissertationMeetingsCountByMonthReportEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetDissertationMeetingsCountByMonthReportRequest>
    .WithActionResult
{
    [HttpGet("/dissertation-meetings/count-by-month-report")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult> HandleAsync(
        GetDissertationMeetingsCountByMonthReportRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetDissertationMeetingsCountByMonthReportQuery(
            request.CouncilId,
            request.StartDateTime,
            request.EndDateTime,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
