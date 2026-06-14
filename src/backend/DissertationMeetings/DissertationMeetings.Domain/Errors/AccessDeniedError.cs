using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Errors;

public sealed class AccessDeniedError : Error
{
    public AccessDeniedError(string message) : base(message)
    {
        Metadata.Add(ErrorConstants.StatusCode, 403);
    }
}
