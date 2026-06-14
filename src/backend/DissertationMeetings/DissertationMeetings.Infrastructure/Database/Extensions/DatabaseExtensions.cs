using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DissertationMeetings.Infrastructure.Database.Extensions;

public static class DatabaseExtensions
{
    public static IHost RunMigrations(this IHost host)
    {
        using var scope = host.Services.CreateScope();

        var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

        runner.MigrateUp();

        return host;
    }
}
