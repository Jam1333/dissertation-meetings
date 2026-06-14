using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceFields.Commands.Delete;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public class DeleteScienceFieldRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public class DeleteScienceFieldEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteScienceFieldRequest>
    .WithActionResult
{
    [HttpDelete("/science-fields/{Id:guid}")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult> HandleAsync(DeleteScienceFieldRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteScienceFieldCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
