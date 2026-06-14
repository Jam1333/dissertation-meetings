namespace SpeechRecognition.HttpClient.Dtos;

public record TranscriptSegment(
    string Speaker,
    double Start,
    double End,
    string Text);
