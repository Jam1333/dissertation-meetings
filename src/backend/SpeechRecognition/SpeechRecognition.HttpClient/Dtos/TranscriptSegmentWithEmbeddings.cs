namespace SpeechRecognition.HttpClient.Dtos;

public record TranscriptSegmentWithEmbeddings(
    string Speaker,
    string AssignedSpeaker,
    double Similarity,
    bool IsReliable,
    bool HasContradiction,
    double Start,
    double End,
    string Text);
