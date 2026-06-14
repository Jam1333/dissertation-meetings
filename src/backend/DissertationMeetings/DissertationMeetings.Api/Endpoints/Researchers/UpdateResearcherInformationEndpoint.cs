using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Commands.UpdateInformation;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public record UpdateResearcherInformationRequestBody(
    string Name,
    string Surname,
    string Patronymic);

public class UpdateResearcherInformationRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateResearcherInformationRequestBody Body { get; init; }
}

public sealed class UpdateResearcherInformationEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateResearcherInformationRequest>
    .WithActionResult
{
    [HttpPut("/researchers/{Id:guid}/information")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult> HandleAsync(UpdateResearcherInformationRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateResearcherInformationCommand(
            request.Id,
            request.Body.Name,
            request.Body.Surname,
            request.Body.Patronymic);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
