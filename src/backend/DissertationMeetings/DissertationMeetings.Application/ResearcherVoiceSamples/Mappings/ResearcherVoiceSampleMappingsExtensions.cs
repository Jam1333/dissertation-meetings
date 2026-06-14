using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Domain.Entities.Researchers;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Mappings;

internal static class ResearcherVoiceSampleMappingsExtensions
{
    public static ResearcherVoiceSampleResponse MapToResponse(this ResearcherVoiceSample researcherVoiceSample)
    {
        return new ResearcherVoiceSampleResponse(
            researcherVoiceSample.Id,
            researcherVoiceSample.FileName,
            researcherVoiceSample.FileContent,
            researcherVoiceSample.ResearcherId,
            researcherVoiceSample.CreatedOnUtc,
            researcherVoiceSample.Irrelevant);
    }

    public static FileResponse MapToFileResponse(this ResearcherVoiceSample researcherVoiceSample)
    {
        return new FileResponse(
            researcherVoiceSample.Researcher is null ? 
            researcherVoiceSample.FileName :
            $"{researcherVoiceSample.Researcher.GetFullName()}{Path.GetExtension(researcherVoiceSample.FileName)}",
            researcherVoiceSample.FileContent);
    }
}
