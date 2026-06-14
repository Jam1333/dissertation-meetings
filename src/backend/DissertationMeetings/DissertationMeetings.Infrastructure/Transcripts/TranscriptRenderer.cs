using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Transcripts;
using DissertationMeetings.Infrastructure.FileSystem;
using Razor.Templating.Core;

namespace DissertationMeetings.Infrastructure.Transcripts;

internal sealed class TranscriptRenderer(
    HtmlFileConverter htmlFileConverter) : ITranscriptRenderer
{
    public async Task<FileResponse> RenderTranscriptAsync(TranscriptData transcriptData)
    {
        string html = await RazorTemplateEngine.RenderAsync(
            "/Views/Transcripts/TranscriptDocument.cshtml",
            transcriptData);

        byte[] fileContent = await htmlFileConverter.ConvertToDocxAsync(html);

        return new FileResponse(
            $"{transcriptData.DissertationMeeting.Topic}.docx",
            fileContent);
    }

    public async Task<FileResponse> RenderTranscriptDebugAsync(TranscriptData transcriptData)
    {
        string html = await RazorTemplateEngine.RenderAsync(
            "/Views/Transcripts/TranscriptDebugDocument.cshtml", 
            transcriptData);

        byte[] fileContent = await htmlFileConverter.ConvertToDocxAsync(html);

        return new FileResponse(
            $"{transcriptData.DissertationMeeting.Topic}(debug).docx",
            fileContent);
    }
}
