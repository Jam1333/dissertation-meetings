using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Errors;

public sealed class ConflictError : Error
{
    public ConflictError(string message) : base(message)
    {
        Metadata.Add(ErrorConstants.StatusCode, 409);
    }
}
