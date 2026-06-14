using DissertationMeetings.Application.Abstractions.Helpers;

namespace DissertationMeetings.Api.Extensions;

public static class FormFileExtensions
{
    public static FileRequest ToFileRequest(this IFormFile formFile)
    {
        return new FileRequest(formFile.FileName, formFile.OpenReadStream());
    }
}
