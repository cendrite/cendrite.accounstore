using System.Reflection;
using API.Common;
using API.Extensions;
using Application.Extensions;
using Infrastructure.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.SetupConfiguration();

builder.AddLogging();
builder.Services.AddObservability();

builder.Services.AddCorsPolicy();

builder.Services.AddApplication(Assembly.Load("Application"));

builder.Services.AddInfrastructure(configuration, Assembly.Load("Infrastructure"));

builder.Services.AddAuthentication(configuration);

builder.Services.AddEndpoints();

builder.Services.AddExceptionHandler<UnauthorizedExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.RegisterMinimalEndpoints();

app.UseCors("Development");

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options.WithTitle("AccountStore.API V1")
        .WithTheme(ScalarTheme.Purple)
        .HideDarkModeToggle()
        .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Axios);
});

if (builder.Environment.IsProduction())
{
    app.Services.ApplyPendingMigrations();
}

try
{
    logger.LogInformation("AccountStore.API is starting up");
    app.Run();
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Application start-up failed");
    throw;
}

public partial class Program;
