namespace DissertationMeetings.Application.Abstractions.Helpers;

public record FileResponse(
    string FileName, 
    byte[] FileContent);
