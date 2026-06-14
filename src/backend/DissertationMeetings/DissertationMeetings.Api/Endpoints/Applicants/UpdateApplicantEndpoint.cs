using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Applicants.Commands.Update;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public record UpdateApplicantRequestBody(string Degree);

public class UpdateApplicantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateApplicantRequestBody Body { get; init; }
}

public sealed class UpdateApplicantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateApplicantRequest>
    .WithActionResult
{
    [HttpPut("/applicants/{Id:guid}")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult> HandleAsync(UpdateApplicantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateApplicantCommand(
            request.Id,
            request.Body.Degree);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
