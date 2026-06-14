using DissertationMeetings.Application.ExpertVoiceSamples.Models;

namespace DissertationMeetings.Application.Experts.Models;

public record ExpertResponse(
    Guid Id,
    string Name,
    string Surname,
    string Patronymic,
    string FullName,
    string? Degree,
    string? PhoneNumber,
    string? Address,
    IEnumerable<ExpertVoiceSampleResponse> ExpertVoiceSamples,
    DateTime CreatedOnUtc,
    bool Irrelevant);
