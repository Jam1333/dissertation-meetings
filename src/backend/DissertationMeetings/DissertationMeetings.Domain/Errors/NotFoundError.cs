using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Errors;

public sealed class NotFoundError : Error
{
    public NotFoundError(string message) : base(message)
    {
        Metadata.Add(ErrorConstants.StatusCode, 404);
    }
}
