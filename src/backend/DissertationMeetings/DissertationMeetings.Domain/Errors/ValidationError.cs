using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Errors;

public sealed class ValidationError : Error
{
    public ValidationError(string message, IEnumerable<string> errorMessages) : base(message)
    {
        Metadata.Add(ErrorConstants.StatusCode, 400);
        Metadata.Add(ErrorConstants.ErrorMessages, errorMessages);
    }
}
