using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Application.Abstractions.Messaging;

public interface IBus
{
    public Task PublishAsync(
        IEvent @event, 
        CancellationToken cancellationToken = default);
}
