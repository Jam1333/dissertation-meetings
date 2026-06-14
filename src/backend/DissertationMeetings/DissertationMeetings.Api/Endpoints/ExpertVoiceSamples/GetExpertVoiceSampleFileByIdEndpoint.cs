using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetById;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Infrastructure.ContentTypes;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public class GetExpertVoiceSampleFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetExpertVoiceSampleByIdFileEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetExpertVoiceSampleByIdRequest>
    .WithActionResult
{
    [HttpGet("/expert-voice-samples/{Id:guid}/file")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult> HandleAsync(GetExpertVoiceSampleByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetExpertVoiceSampleByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? 
            File(
                result.Value.FileContent, 
                ContentTypeExtensions.GetMimeTypeFromExtension(result.Value.FileName),
                fileDownloadName: result.Value.FileName) : 
            result.ToProblemDetails();
    }
}
