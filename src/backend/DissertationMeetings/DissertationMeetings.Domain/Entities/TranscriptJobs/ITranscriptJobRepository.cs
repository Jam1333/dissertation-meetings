namespace DissertationMeetings.Domain.Entities.TranscriptJobs;

public interface ITranscriptJobRepository
{
    Task CreateAsync(TranscriptJob transcriptJob);
    Task<List<TranscriptJob>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? dissertationMeetingId = null,
        bool ignoreIrrelevant = false);
    Task<int> GetCountAsync(
        string? searchTerm = null,
        Guid? dissertationMeetingId = null,
        bool ignoreIrrelevant = false);
    Task<TranscriptJob?> GetByIdAsync(
        Guid id, 
        bool includeAudio = false, 
        bool includeTranscript = false,
        bool includeTranscriptDebug = false);
    Task UpdateAsync(TranscriptJob transcriptJob);
    Task DeleteAsync(TranscriptJob transcriptJob);
    Task<int> DeleteAllStalledAsync();
}
