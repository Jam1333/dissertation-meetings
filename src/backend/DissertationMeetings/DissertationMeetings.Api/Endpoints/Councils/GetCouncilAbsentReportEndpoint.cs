using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Queries.GetAbsentReport;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Razor.Templating.Core;

namespace DissertationMeetings.Api.Endpoints.Councils;

public class GetCouncilAbsentReportRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public DateTime? StartDateTime { get; init; }
    [FromQuery]
    public DateTime? EndDateTime { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetCouncilAbsentReportEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetCouncilAbsentReportRequest>
    .WithActionResult
{
    [HttpGet("/councils/{Id:guid}/absent-report")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult> HandleAsync(GetCouncilAbsentReportRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetCouncilAbsentReportQuery(
            request.Id,
            request.StartDateTime,
            request.EndDateTime,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
