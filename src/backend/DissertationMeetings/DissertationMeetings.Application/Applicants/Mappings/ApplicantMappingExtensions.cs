using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Mappings;
using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Application.Researchers.Mappings;
using DissertationMeetings.Domain.Entities.Aspirants;

namespace DissertationMeetings.Application.Applicants.Mappings;

internal static class ApplicantMappingExtensions
{
    public static ApplicantResponse MapToResponse(this Applicant applicant)
    {
        return new ApplicantResponse(
            applicant.Id,
            applicant.Degree,
            applicant.ResearcherId,
            applicant.Researcher?.MapToResponse(),
            applicant.ApplicantDocuments.Select(ad => ad.MapToResponse()),
            applicant.CreatedOnUtc,
            applicant.Irrelevant);
    }

    public static IEnumerable<FileResponse> MapToFileResponses(this Applicant applicant)
    {
        return applicant
            .Researcher
            .ResearcherVoiceSamples
            .Select(rvs => new FileResponse(
                $"{applicant.Researcher.GetFullName()} (Соискатель){Path.GetExtension(rvs.FileName)}",
                rvs.FileContent));
    }

    public static Speaker MapToSpeaker(this Applicant applicant)
    {
        return new Speaker(
            applicant.Researcher.GetFullName(),
            "Соискатель");
    }
}
