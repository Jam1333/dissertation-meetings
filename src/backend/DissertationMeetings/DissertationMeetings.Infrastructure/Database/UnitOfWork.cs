using DissertationMeetings.Application.Abstractions.Database;

namespace DissertationMeetings.Infrastructure.Database;

internal sealed class UnitOfWork(AppDataConnection dataConnection) : IUnitOfWork
{
    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        return dataConnection.CommitTransactionAsync(cancellationToken);
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        return dataConnection.RollbackTransactionAsync(cancellationToken);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return dataConnection.BeginTransactionAsync(cancellationToken);
    }
}
