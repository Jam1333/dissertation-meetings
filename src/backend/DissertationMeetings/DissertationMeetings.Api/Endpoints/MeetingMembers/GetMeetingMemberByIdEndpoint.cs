using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Application.MeetingMembers.Queries.GetById;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public class GetMeetingMemberByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetMeetingMemberByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetMeetingMemberByIdRequest>
    .WithActionResult<MeetingMemberResponse>
{
    [HttpGet("/meeting-members/{Id:guid}")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult<MeetingMemberResponse>> HandleAsync(
        GetMeetingMemberByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetMeetingMemberByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
