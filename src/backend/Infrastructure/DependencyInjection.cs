using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Infrastructure.AI;
using AiLearningPlatform.Infrastructure.Mcp;
using AiLearningPlatform.Infrastructure.Persistence;
using AiLearningPlatform.Infrastructure.Persistence.Repositories;
using AiLearningPlatform.Infrastructure.Sidecar;
using AiLearningPlatform.Infrastructure.VectorStore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiLearningPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration["DB_CONNECTION_STRING"]));

        // Repositories
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IAppRepository, AppRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IProgressRepository, ProgressRepository>();

        // AI / external clients
        services.AddHttpClient<IGeminiClient, GeminiClient>(c =>
            c.BaseAddress = new Uri(configuration["GEMINI_BASE_URL"]!));

        services.AddHttpClient<IDeepAgentsClient, DeepAgentsClient>(c =>
            c.BaseAddress = new Uri(configuration["SIDECAR_BASE_URL"]!));

        services.AddHttpClient<IMcpClient, McpClient>(c =>
            c.BaseAddress = new Uri(configuration["MCP_BASE_URL"]!));

        services.AddSingleton<IVectorStoreService, QdrantVectorStoreService>();

        return services;
    }
}
