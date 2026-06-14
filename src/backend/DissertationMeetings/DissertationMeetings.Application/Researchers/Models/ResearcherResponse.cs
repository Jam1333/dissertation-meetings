using DissertationMeetings.Application.ResearcherVoiceSamples.Models;

namespace DissertationMeetings.Application.Researchers.Models;

public record ResearcherResponse(
    Guid Id,
    string Name,
    string Surname,
    string Patronymic,
    string FullName,
    string? PhoneNumber,
    string? Address,
    IEnumerable<ResearcherVoiceSampleResponse> ResearcherVoiceSamples,
    DateTime CreatedOnUtc,
    bool Irrelevant);
