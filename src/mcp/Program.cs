using McpServer.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.AddScoped<IToolExecutionService, ToolExecutionService>();

var app = builder.Build();
app.UseRouting();
app.MapControllers();
app.Run();
