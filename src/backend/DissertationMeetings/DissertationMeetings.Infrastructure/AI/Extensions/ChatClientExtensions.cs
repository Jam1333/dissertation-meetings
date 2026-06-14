using Microsoft.Extensions.AI;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DissertationMeetings.Infrastructure.AI.Extensions;

public static class ChatClientExtensions
{
    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static async Task<T?> GetResponseWithReasoningAsync<T>(
        this IChatClient chatClient,
        string prompt,
        ChatOptions? chatOptions = null)
    {
        try
        {
            ChatResponse response = await chatClient.GetResponseAsync(prompt, chatOptions);

            string rawJson = response.GetTextWithoutReasoning();

            return JsonSerializer.Deserialize<T>(rawJson, SerializerOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }
}
