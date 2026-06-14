using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Commands.UpdateInformation;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public record UpdateExpertInformationRequestBody(
    string Name,
    string Surname,
    string Patronymic,
    string? Degree);

public class UpdateExpertInformationRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateExpertInformationRequestBody Body { get; init; }
}

public class UpdateExpertInformationEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateExpertInformationRequest>
    .WithActionResult
{
    [HttpPut("/experts/{Id:guid}/information")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult> HandleAsync(UpdateExpertInformationRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateExpertInformationCommand(
            request.Id,
            request.Body.Name,
            request.Body.Surname,
            request.Body.Patronymic,
            request.Body.Degree);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
