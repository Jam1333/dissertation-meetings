using Microsoft.AspNetCore.StaticFiles;

namespace DissertationMeetings.Infrastructure.ContentTypes;

public static class ContentTypeExtensions
{
    private const string DefaultContentType = "application/octet-stream";

    public static string GetMimeTypeFromExtension(string filename)
    {
        var provider = new FileExtensionContentTypeProvider();

        if (provider.TryGetContentType(filename, out string? contentType))
        {
            return contentType;
        }

        return DefaultContentType;
    }
}
