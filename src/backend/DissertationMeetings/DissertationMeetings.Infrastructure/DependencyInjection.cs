using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Database;
using DissertationMeetings.Application.Abstractions.Messaging;
using DissertationMeetings.Application.Abstractions.Reports;
using DissertationMeetings.Application.Abstractions.Transcripts;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Infrastructure.AI;
using DissertationMeetings.Infrastructure.Database;
using DissertationMeetings.Infrastructure.Database.Repositories;
using DissertationMeetings.Infrastructure.FileSystem;
using DissertationMeetings.Infrastructure.Jobs;
using DissertationMeetings.Infrastructure.Messaging;
using DissertationMeetings.Infrastructure.Reports;
using DissertationMeetings.Infrastructure.Transcripts;
using FluentMigrator.Runner;
using LinqToDB;
using LinqToDB.AspNet;
using LinqToDB.AspNet.Logging;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using Refit;
using SpeechRecognition.HttpClient.Abstractions;
using System.ClientModel;

namespace DissertationMeetings.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Database
        services.AddFluentMigratorCore()
                .ConfigureRunner(rb => rb
                    .AddPostgres()
                    .WithGlobalConnectionString(configuration.GetConnectionString("Database"))
                    .ScanIn(assembly).For.All())
                .AddLogging(lb => lb.AddFluentMigratorConsole())
                .BuildServiceProvider(false);

        services.AddLinqToDBContext<AppDataConnection>((provider, options)
            => options
                .UsePostgreSQL(configuration.GetConnectionString("Database") ?? throw new ApplicationException("Database connection string is not specified"))
                .UseDefaultLogging(provider));

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IScienceFieldRepository, ScienceFieldRepository>();
        services.AddScoped<IScientificSpecialitiesGroupRepository, ScientificSpecialtiesGroupRepository>();
        services.AddScoped<IScientificSpecialityRepository, ScientificSpecialityRepository>();
        services.AddScoped<ISpecialityScienceBranchRepository, SpecialityScienceBranchRepository>();
        services.AddScoped<IScienceBranchRepository, ScienceBranchRepository>();

        services.AddScoped<IResearcherRepository, ResearcherRepository>();
        services.AddScoped<IResearcherVoiceSampleRepository, ResearcherVoiceSampleRepository>();

        services.AddScoped<IApplicantRepository, ApplicantRepository>();
        services.AddScoped<IApplicantDocumentRepository, ApplicantDocumentRepository>();

        services.AddScoped<IExpertRepository, ExpertRepository>();
        services.AddScoped<IExpertVoiceSampleRepository, ExpertVoiceSampleRepository>();

        services.AddScoped<ICouncilRepository, CouncilRepository>();
        services.AddScoped<ICouncilSpecialityRepository, CouncilSpecialityRepository>();
        services.AddScoped<ICouncilMemberRepository, CouncilMemberRepository>();
        services.AddScoped<ICouncilMemberRoleRepository, CouncilMemberRoleRepository>();

        services.AddScoped<IDissertationMeetingRepository, DissertationMeetingRepository>();
        services.AddScoped<IDissertationMeetingResultRepository, DissertationMeetingResultRepository>();
        services.AddScoped<IDissertationMeetingDocumentRepository, DissertationMeetingDocumentRepository>();

        services.AddScoped<IMeetingMemberRepository, MeetingMemberRepository>();
        services.AddScoped<IMeetingMemberRoleRepository, MeetingMemberRoleRepository>();

        services.AddScoped<ITranscriptJobRepository, TranscriptJobRepository>();

        // AI
        services
            .AddRefitClient<ISpeechRecognitionApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(configuration.GetConnectionString("SpeechRecognition") ?? string.Empty);
                c.Timeout = TimeSpan.FromHours(12);
            });

        var chatClient = new OpenAI.Chat.ChatClient(
            configuration["DeepSeek:Model"],
            new ApiKeyCredential(configuration["Deepseek:ApiKey"] ?? string.Empty),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(configuration.GetConnectionString("DeepSeek") ?? "https://api.deepseek.com"),
                NetworkTimeout = TimeSpan.FromSeconds(600),
            });

        services.AddChatClient(chatClient.AsIChatClient());

        services.AddSingleton<ITranscriptBuilder, TranscriptBuilder>();

        services.AddSingleton<ITextUpgrader, TextUpgrader>();
        services.AddSingleton<ISpeakerAssigner, SpeakerAssigner>();

        // Messaging
        services.AddSingleton<InMemoryMessageQueue>();

        services.AddHostedService<EventProcessorBackgroundJob>();
        services.AddSingleton<IBus, Bus>();

        // File system
        services.AddSingleton<HtmlFileConverter>();

        // Reports
        services.AddSingleton<IReportRenderer, ReportRenderer>();

        // Transcripts
        services.AddSingleton<ITranscriptRenderer, TranscriptRenderer>();

        // Jobs
        services.AddHostedService<DeleteStalledTranscriptJobsBackgroundJob>();

        return services;
    }
}
