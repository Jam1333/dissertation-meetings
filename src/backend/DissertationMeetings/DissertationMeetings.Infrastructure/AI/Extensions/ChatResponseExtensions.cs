using Microsoft.Extensions.AI;
using System.Text.RegularExpressions;

namespace DissertationMeetings.Infrastructure.AI.Extensions;

internal static class ChatResponseExtensions
{
    public static string GetTextWithoutReasoning(this ChatResponse chatResponse)
    {
        return Regex
            .Replace(chatResponse.Text, "<think>[\\s\\S]*?</think>", string.Empty)
            .Replace("```json", string.Empty)
            .Replace("```", string.Empty)
            .Trim();
    }
}
