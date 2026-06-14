using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Commands.Create;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public record CreateExpertRequest(
    string Name,
    string Surname,
    string Patronymic,
    string? Degree,
    string? PhoneNumber,
    string? Address);

public sealed class CreateExpertEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateExpertRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/experts")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateExpertRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateExpertCommand(
            request.Name,
            request.Surname,
            request.Patronymic,
            request.Degree,
            request.PhoneNumber,
            request.Address);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
