using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Infrastructure.AI.Extensions;
using DissertationMeetings.Infrastructure.Database;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using System.Text;
using System.Text.Json;

namespace DissertationMeetings.Api.Endpoints;

public record TextSegmentRequest(
        int Index,
        string Text);

public record TestRequest(
    IFormFile? Audio,
    IEnumerable<IFormFile>? VoiceSamples);

public sealed class TestEndpoint(
    AppDataConnection appDataConnection,
    IDissertationMeetingRepository dissertationMeetingRepository,
    IMeetingMemberRepository meetingMemberRepository,
    IApplicantRepository applicantRepository,
    ITranscriptBuilder transcriptBuilder,
    ITranscriptJobRepository transcriptJobRepository,
    IChatClient chatClient)
    : EndpointBaseAsync
    .WithRequest<TestRequest>
    .WithActionResult
{
    [HttpPost("/test")]
    public override async Task<ActionResult> HandleAsync(
        [FromForm] TestRequest request, 
        CancellationToken cancellationToken = default)
    {
        return Ok(await transcriptJobRepository.GetAllAsync(1, 10));

        //var audioFileRequest = request.Audio.ToFileRequest();
        //var voiceSamplesRequest = request.VoiceSamples.Select(vs => vs.ToFileRequest());

        //var segments = await transcriptBuilder.GetSegmentsAsync(
        //    new FileResponse(audioFileRequest.FileName, await audioFileRequest.ReadAllBytesAsync()),
        //    voiceSamplesRequest.Select(vs => new FileResponse(vs.FileName, vs.ReadAllBytesAsync().Result)),
        //    3,
        //    3);

        //return Ok(segments);

        //var dissertationMeetings = await appDataConnection.DissertationMeetings
        //    .LoadWith(dm => dm.Applicant)
        //    .ThenLoad(a => a.Researcher)
        //    .ThenLoad(r => r.ResearcherVoiceSamples)
        //    .LoadWith(dm => dm.Applicant)
        //    .ThenLoad(a => a.ApplicantDocuments)
        //    .LoadWith(dm => dm.CouncilSpeciality)
        //    .ThenLoad(cs => cs.Council)
        //    .LoadWith(dm => dm.CouncilSpeciality)
        //    .ThenLoad(cs => cs.SpecialityScienceBranch)
        //    .ThenLoad(ssb => ssb.ScientificSpeciality)
        //    .LoadWith(dm => dm.CouncilSpeciality)
        //    .ThenLoad(cs => cs.SpecialityScienceBranch)
        //    .ThenLoad(ssb => ssb.ScienceBranch)
        //    .LoadWith(dm => dm.DissertationMeetingResult)
        //    .LoadWithProjection(dm => dm.MeetingMembers)
        //    .LoadWithProjection(dm => dm.DissertationMeetingDocuments)
        //    .ToArrayAsync();

        //return Ok(dissertationMeetings);

        //Guid applicantId = (await applicantRepository.GetAllAsync(1, 10)).Select(a => a.Id).First();

        //return Ok(await applicantRepository.GetByIdAsync(applicantId, true, true));

        //return Ok(await appDataConnection.ExpertVoiceSamples.IgnoreProperty([nameof(ExpertVoiceSample.FileName), nameof(ExpertVoiceSample.FileContent)]).ToArrayAsync());

        //return Ok(
        //    await appDataConnection
        //        .Applicants
        //        .IgnoreProperty(
        //            nameof(Applicant.Degree), 
        //            nameof(Applicant.Researcher), 
        //            nameof(Applicant.DissertationMeetings))
        //        .SingleOrDefaultAsync()
        //);

        //return Ok(await dissertationMeetingRepository.GetAllAsync(1, 100));

        //return Ok(await meetingMemberRepository.GetAllAsync(1, 100, includeVoiceSample: true));
    }
}
