using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetings.Commands.Create;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public record CreateDissertationMeetingRequest(
    string Topic,
    string DissertationType,
    string DefencePlace,
    Guid ApplicantId,
    Guid CouncilSpecialityId,
    DateTime DefenceDateTime);

public sealed class CreateDissertationMeetingEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateDissertationMeetingRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/dissertation-meetings")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateDissertationMeetingRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateDissertationMeetingCommand(
            request.Topic,
            request.DissertationType,
            request.DefencePlace,
            request.ApplicantId,
            request.CouncilSpecialityId,
            request.DefenceDateTime);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
