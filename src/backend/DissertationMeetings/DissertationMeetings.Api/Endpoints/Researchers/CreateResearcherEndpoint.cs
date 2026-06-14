using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Commands.Create;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public record CreateResearcherRequest(
    string Name, 
    string Surname, 
    string Patronymic, 
    string? PhoneNumber, 
    string? Address);

public sealed class CreateResearcherEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateResearcherRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/researchers")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateResearcherRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateResearcherCommand(
            request.Name,
            request.Surname,
            request.Patronymic,
            request.PhoneNumber,
            request.Address);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
