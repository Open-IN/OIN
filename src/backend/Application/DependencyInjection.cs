using AiLearningPlatform.Application.AI.Commands;
using AiLearningPlatform.Application.AI.Queries;
using AiLearningPlatform.Application.Apps.Commands;
using AiLearningPlatform.Application.Apps.Queries;
using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Students.Commands;
using AiLearningPlatform.Application.Students.Queries;
using AiLearningPlatform.Application.Tasks.Commands;
using AiLearningPlatform.Application.Tasks.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace AiLearningPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Students — Commands
        services.AddScoped<ICommandHandler<RegisterStudentCommand, Guid>, RegisterStudentCommandHandler>();
        services.AddScoped<ICommandHandler<SubmitPersonalityAssessmentCommand, Unit>, SubmitPersonalityAssessmentCommandHandler>();
        services.AddScoped<ICommandHandler<UploadMaterialCommand, Guid>, UploadMaterialCommandHandler>();

        // Students — Queries
        services.AddScoped<IQueryHandler<GetStudentProfileQuery, StudentProfileDto?>, GetStudentProfileQueryHandler>();
        services.AddScoped<IQueryHandler<GetStudentProgressQuery, StudentProgressDto?>, GetStudentProgressQueryHandler>();

        // Tasks — Commands
        services.AddScoped<ICommandHandler<GenerateTaskCommand, GenerateTaskResult>, GenerateTaskCommandHandler>();
        services.AddScoped<ICommandHandler<GenerateNextTaskCommand, GenerateTaskResult>, GenerateNextTaskCommandHandler>();
        services.AddScoped<ICommandHandler<GenerateBulkTasksCommand, int>, GenerateBulkTasksCommandHandler>();
        services.AddScoped<ICommandHandler<StartTaskCommand, Unit>, StartTaskCommandHandler>();

        // Tasks — Queries
        services.AddScoped<IQueryHandler<GetStudentTasksQuery, IReadOnlyList<TaskDto>>, GetStudentTasksQueryHandler>();
        services.AddScoped<IQueryHandler<GetTaskQuery, TaskDto?>, GetTaskQueryHandler>();

        // Apps — Commands
        services.AddScoped<ICommandHandler<GenerateAppCommand, GenerateAppResult>, GenerateAppCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteAppCommand, Unit>, DeleteAppCommandHandler>();
        services.AddScoped<ICommandHandler<IterateAppCommand, IterateAppResult>, IterateAppCommandHandler>();

        // Apps — Queries
        services.AddScoped<IQueryHandler<GetAppQuery, AppDto?>, GetAppQueryHandler>();
        services.AddScoped<IQueryHandler<ListAppsQuery, IReadOnlyList<AppDto>>, ListAppsQueryHandler>();

        // AI — Commands
        services.AddScoped<ICommandHandler<ReviewPrCommand, Unit>, ReviewPrCommandHandler>();

        // AI — Queries
        services.AddScoped<IQueryHandler<GetHintQuery, string>, GetHintQueryHandler>();

        return services;
    }
}
