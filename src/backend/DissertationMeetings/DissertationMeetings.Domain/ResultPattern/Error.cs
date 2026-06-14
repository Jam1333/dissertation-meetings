namespace DissertationMeetings.Domain.ResultPattern;

public class Error
{
    public string Message { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = [];

    public Error(string message)
    {
        Message = message;
    }


    public Exception ToException()
    {
        return new ApplicationException(Message);
    }
}
