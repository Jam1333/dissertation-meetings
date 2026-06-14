using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Infrastructure.ContentTypes;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Extensions;

public static class FileResponseExtensions
{
    public static FileContentResult ToFileContentResult(this FileResponse fileResponse)
    {
        return new FileContentResult(
            fileResponse.FileContent,
            ContentTypeExtensions.GetMimeTypeFromExtension(fileResponse.FileName))
        {
            FileDownloadName = fileResponse.FileName,
        };
    }
}
