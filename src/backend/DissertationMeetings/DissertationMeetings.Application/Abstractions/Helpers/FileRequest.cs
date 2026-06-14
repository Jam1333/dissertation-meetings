namespace DissertationMeetings.Application.Abstractions.Helpers;

public record FileRequest(string FileName, Stream Stream) : IDisposable
{
    public async Task<byte[]> ReadAllBytesAsync()
    {
        using (MemoryStream ms = new MemoryStream())
        {
            await Stream.CopyToAsync(ms);
            return ms.ToArray();
        }
    }

    public void Dispose()
    {
        Stream.Dispose();
    }
}
