using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DissertationMeetings.Infrastructure.Jobs;

internal sealed class DeleteStalledTranscriptJobsBackgroundJob(
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        var transcriptJobRepository = scope.ServiceProvider.GetRequiredService<ITranscriptJobRepository>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DeleteStalledTranscriptJobsBackgroundJob>>();

        logger.LogInformation("Delete stalled transcript jobs background job started");

        while (!stoppingToken.IsCancellationRequested) 
        {
            try
            {
                int deletedCount = await transcriptJobRepository.DeleteAllStalledAsync();

                logger.LogInformation(
                    "Executed stalled transcript jobs deletion (deleted count: {DeletedCount})",
                    deletedCount);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
            finally
            {
                await Task.Delay(TimeSpan.FromMinutes(60));
            }
        }

        logger.LogInformation("Delete stalled transcript jobs background job stopped");
    }
}
