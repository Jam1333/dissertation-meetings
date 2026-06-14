using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Experts;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Mappings;

internal static class ExpertVoiceSampleMappingExtensions
{
    public static ExpertVoiceSampleResponse MapToResponse(this ExpertVoiceSample expertVoiceSample)
    {
        return new ExpertVoiceSampleResponse(
            expertVoiceSample.Id,
            expertVoiceSample.FileName,
            expertVoiceSample.FileContent,
            expertVoiceSample.ExpertId,
            expertVoiceSample.CreatedOnUtc,
            expertVoiceSample.Irrelevant);
    }

    public static FileResponse MapToFileResponse(this ExpertVoiceSample expertVoiceSample)
    {
        return new FileResponse(
            expertVoiceSample.Expert is null ? 
            expertVoiceSample.FileName : 
            $"{expertVoiceSample.Expert.GetFullName()}{Path.GetExtension(expertVoiceSample.FileName)}",
            expertVoiceSample.FileContent);
    }
}
