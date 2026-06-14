using DissertationMeetings.Domain.Primitives;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DissertationMeetings.Infrastructure.Messaging;

internal sealed class EventProcessorBackgroundJob(
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        var messageQueue = scope.ServiceProvider.GetRequiredService<InMemoryMessageQueue>();
        var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<EventProcessorBackgroundJob>>();

        logger.LogInformation("Event processor background job started consuming events");

        await foreach (IEvent @event in messageQueue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await publisher.Publish(@event, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
        }

        logger.LogInformation("Event processor background job stopped consuming events");
    }
}
