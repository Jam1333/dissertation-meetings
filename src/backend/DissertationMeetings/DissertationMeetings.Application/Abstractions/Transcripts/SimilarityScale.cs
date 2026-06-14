namespace DissertationMeetings.Application.Abstractions.Transcripts;

public static class SimilarityScale
{
    public static string SimilarityToString(double similarity)
    {
        return similarity switch
        {
            < 0.2 => "Не определено",
            < 0.37 => "Не исключено",
            < 0.64 => "Вероятнее всего",
            < 0.8 => "Почти уверен",
            _ => "Абсолютно уверен"
        };
    }
}
