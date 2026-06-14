using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Applicants;

public static class ApplicantDocumentErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Applicant document with id='{id}' was not found");
}
