using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Applicants;

public static class ApplicantErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Applicant with id='{id}' was not found");
}
