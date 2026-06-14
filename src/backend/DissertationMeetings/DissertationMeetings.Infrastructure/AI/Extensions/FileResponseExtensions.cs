using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Infrastructure.ContentTypes;
using Refit;

namespace DissertationMeetings.Infrastructure.AI.Extensions;

internal static class FileResponseExtensions
{
    public static ByteArrayPart MapToByteArrayPart(this FileResponse fileResponse)
    {
        return new ByteArrayPart(
            fileResponse.FileContent, 
            fileResponse.FileName,
            ContentTypeExtensions.GetMimeTypeFromExtension(fileResponse.FileName));
    }
}
