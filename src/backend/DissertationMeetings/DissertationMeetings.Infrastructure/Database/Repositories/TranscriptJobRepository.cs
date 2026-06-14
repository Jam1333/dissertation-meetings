using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.Primitives;
using DissertationMeetings.Infrastructure.Database.Extensions;
using LinqToDB;

namespace DissertationMeetings.Infrastructure.Database.Repositories;

internal sealed class TranscriptJobRepository(
    AppDataConnection dataConnection) : ITranscriptJobRepository
{
    public Task CreateAsync(TranscriptJob transcriptJob)
    {
        return dataConnection.InsertAsync(transcriptJob);
    }

    public Task<int> DeleteAllStalledAsync()
    {
        return dataConnection.TranscriptJobs
            .Where(tj =>
                tj.Status == JobStatus.InProcess &&
                tj.CreatedOnUtc.AddHours(12) <= DateTime.UtcNow)
            .DeleteAsync();
    }

    public Task DeleteAsync(TranscriptJob transcriptJob)
    {
        return dataConnection.DeleteAsync(transcriptJob);
    }

    public Task<List<TranscriptJob>> GetAllAsync(
        int page, 
        int pageSize, 
        string? searchTerm = null, 
        Guid? dissertationMeetingId = null,
        bool ignoreIrrelevant = false)
    {
        IQueryable<TranscriptJob> transcriptJobs = dataConnection.TranscriptJobs;

        if (searchTerm is not null)
        {
            transcriptJobs = transcriptJobs.Where(tj => tj.AudioFileName.Contains(searchTerm));
        }

        if (dissertationMeetingId is not null)
        {
            transcriptJobs = transcriptJobs.Where(tj => tj.DissertationMeetingId == dissertationMeetingId);
        }

        if (ignoreIrrelevant)
        {
            transcriptJobs = transcriptJobs.Where(tj => !tj.Irrelevant);
        }

        transcriptJobs = transcriptJobs.IgnoreProperty(
            nameof(TranscriptJob.AudioFileContent), 
            nameof(TranscriptJob.TranscriptFileContent),
            nameof(TranscriptJob.TranscriptDebugFileContent),
            nameof(TranscriptJob.DissertationMeeting));

        return transcriptJobs
            .ApplyPagination(page, pageSize)
            .ToListAsync();
    }

    public Task<TranscriptJob?> GetByIdAsync(
        Guid id, 
        bool includeAudio = false, 
        bool includeTranscript = false,
        bool includeTranscriptDebug = false)
    {
        IQueryable<TranscriptJob> transcriptJobs = dataConnection.TranscriptJobs;

        List<string> ignoredColumns = [nameof(TranscriptJob.DissertationMeeting)];

        if (!includeAudio)
        {
            ignoredColumns.Add(nameof(TranscriptJob.AudioFileContent));
        }

        if (!includeTranscript)
        {
            ignoredColumns.Add(nameof(TranscriptJob.TranscriptFileContent));
        }

        if (!includeTranscriptDebug)
        {
            ignoredColumns.Add(nameof(TranscriptJob.TranscriptDebugFileContent));
        }

        return transcriptJobs
            .IgnoreProperty(ignoredColumns)
            .SingleOrDefaultAsync(tj => tj.Id == id);
    }

    public Task<int> GetCountAsync(
        string? searchTerm = null, 
        Guid? dissertationMeetingId = null, 
        bool ignoreIrrelevant = false)
    {
        IQueryable<TranscriptJob> transcriptJobs = dataConnection.TranscriptJobs;

        if (searchTerm is not null)
        {
            transcriptJobs = transcriptJobs.Where(tj => tj.AudioFileName.Contains(searchTerm));
        }

        if (dissertationMeetingId is not null)
        {
            transcriptJobs = transcriptJobs.Where(tj => tj.DissertationMeetingId == dissertationMeetingId);
        }

        if (ignoreIrrelevant)
        {
            transcriptJobs = transcriptJobs.Where(tj => !tj.Irrelevant);
        }

        return transcriptJobs.CountAsync();
    }

    public Task UpdateAsync(TranscriptJob transcriptJob)
    {
        var updateQuery = dataConnection.TranscriptJobs
            .Where(tj => tj.Id == transcriptJob.Id)
            .Set(tj => tj.Status, transcriptJob.Status)
            .Set(tf => tf.ErrorMessage, transcriptJob.ErrorMessage)
            .Set(tj => tj.Irrelevant, transcriptJob.Irrelevant);

        if (transcriptJob.TranscriptFileName is not null && 
            transcriptJob.TranscriptFileContent is not null)
        {
            updateQuery = updateQuery
                .Set(tj => tj.TranscriptFileName, transcriptJob.TranscriptFileName)
                .Set(tj => tj.TranscriptFileContent, transcriptJob.TranscriptFileContent);
        }

        if (transcriptJob.TranscriptDebugFileName is not null &&
            transcriptJob.TranscriptDebugFileContent is not null)
        {
            updateQuery = updateQuery
                .Set(tj => tj.TranscriptDebugFileName, transcriptJob.TranscriptDebugFileName)
                .Set(tj => tj.TranscriptDebugFileContent, transcriptJob.TranscriptDebugFileContent);
        }

        return updateQuery.UpdateAsync();
    }
}
