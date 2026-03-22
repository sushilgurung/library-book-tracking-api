using Application;
using Infrastructure;
using Infrastructure.Persistence.Extensions;
using Serilog;

try
{
    var builder = WebApplication.CreateBuilder(args);

    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            path: "./logs/log-.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true)
        .CreateLogger();

    builder.Host.UseSerilog();

    Log.Information("Starting Library Book Tracking API");

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Library Book Tracking API",
            Version = "v1"
        });
        c.EnableAnnotations();
    });

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    bool swaggerEnabled = builder.Configuration.GetValue<bool?>("Swagger:Enabled")
        ?? app.Environment.IsDevelopment();


    if (swaggerEnabled)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
    }

    await app.ApplyMigrationsAsync();


    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    Log.Information("Application started successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly. Error: {ErrorMessage}", ex.Message);
}
finally
{
    Log.CloseAndFlush();
}


public partial class Program { }
