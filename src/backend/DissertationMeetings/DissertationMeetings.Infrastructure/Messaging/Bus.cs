using DissertationMeetings.Application.Abstractions.Messaging;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Infrastructure.Messaging;

internal sealed class Bus(
    InMemoryMessageQueue messageQueue) : IBus
{
    public async Task PublishAsync(IEvent @event, CancellationToken cancellationToken = default)
    {
        await messageQueue.Writer.WriteAsync(@event, cancellationToken);
    }
}
