using DissertationMeetings.Application.Abstractions.Behavior;
using DissertationMeetings.Domain.Abstractions;
using DissertationMeetings.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DissertationMeetings.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Domain services
        services.AddSingleton<IReportDomainService, ReportDomainService>();

        // Application services
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediator(options =>
        {
            options.GenerateTypesAsInternal = true;
            options.ServiceLifetime = ServiceLifetime.Scoped;

            options.PipelineBehaviors = 
            [
                typeof(ValidationBehavior<,>)
            ];
        });

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }
}
