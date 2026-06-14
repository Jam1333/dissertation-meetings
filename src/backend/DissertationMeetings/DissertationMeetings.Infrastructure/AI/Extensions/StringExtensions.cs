namespace DissertationMeetings.Infrastructure.AI.Extensions;

internal static class StringExtensions
{
    public static int GetWordsCount(this string s)
    {
        return s.Count(c => c == ' ') + 1;
    }
}
