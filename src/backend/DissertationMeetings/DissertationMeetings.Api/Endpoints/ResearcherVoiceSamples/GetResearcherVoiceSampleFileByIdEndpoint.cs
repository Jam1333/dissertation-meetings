using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetById;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Infrastructure.ContentTypes;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public class GetResearcherVoiceSampleFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetResearcherVoiceSampleFileByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetResearcherVoiceSampleByIdRequest>
    .WithActionResult
{
    [HttpGet("/researcher-voice-samples/{Id:guid}/file")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult> HandleAsync(GetResearcherVoiceSampleByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetResearcherVoiceSampleByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? 
            File(
                result.Value.FileContent,
                ContentTypeExtensions.GetMimeTypeFromExtension(result.Value.FileName),
                fileDownloadName: result.Value.FileName) : 
            result.ToProblemDetails();
    }
}
