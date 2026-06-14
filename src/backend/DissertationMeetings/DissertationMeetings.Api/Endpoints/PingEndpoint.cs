using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints;

public class PingEndpoint : EndpointBaseSync
    .WithoutRequest
    .WithActionResult<string>
{
    [AllowAnonymous]
    [HttpGet("/ping")]
    public override ActionResult<string> Handle()
    {
        return Ok("pong");
    }
}
