using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Errors;

public sealed class UnauthorizedError : Error
{
    public UnauthorizedError(string message) : base(message)
    {
        Metadata.Add(ErrorConstants.StatusCode, 401);
    }
}
