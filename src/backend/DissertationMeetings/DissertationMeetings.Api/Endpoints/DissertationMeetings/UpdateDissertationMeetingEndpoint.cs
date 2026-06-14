using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetings.Commands.Update;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public record UpdateDissertationMeetingRequestBody(
    string Topic,
    string DissertationType,
    string DefencePlace,
    DateTime DefenceDateTime);

public class UpdateDissertationMeetingRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateDissertationMeetingRequestBody Body { get; init; }
}

public sealed class UpdateDissertationMeetingEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateDissertationMeetingRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meetings/{Id:guid}")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult> HandleAsync(UpdateDissertationMeetingRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateDissertationMeetingCommand(
            request.Id,
            request.Body.Topic,
            request.Body.DissertationType,
            request.Body.DefencePlace,
            request.Body.DefenceDateTime);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
