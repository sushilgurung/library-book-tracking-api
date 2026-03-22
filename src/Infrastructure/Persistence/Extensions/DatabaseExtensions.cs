using Infrastructure.Persistence.Contexts;
using Infrastructure.Persistence.Data.Seed;
using Infrastructure.Persistence.Interceptors;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Extensions;

/// <summary>
/// Extension methods for database operations.
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Adds SQL Server database context with retry and resilience policies.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="connectionString">The database connection string.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddSqlServerContext(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddSingleton<CommandLoggingInterceptor>();

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            CommandLoggingInterceptor loggingInterceptor = serviceProvider.GetRequiredService<CommandLoggingInterceptor>();

            options.UseSqlServer(
                connectionString,
                sqlServerOptions =>
                {
                    sqlServerOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "dbo");
                    sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                    sqlServerOptions.CommandTimeout(60);
                })
                .AddInterceptors(loggingInterceptor);
        });

        return services;
    }

    /// <summary>
    /// Applies pending database migrations.
    /// </summary>
    /// <param name="app">The web application.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        app.Logger.LogInformation("{FunctionName} Applying Database Migrations...", nameof(ApplyMigrationsAsync));
        
        using IServiceScope serviceScope = app.Services.CreateAsyncScope();
        IServiceProvider scopedProvider = serviceScope.ServiceProvider;
        
        try
        {
            ApplicationDbContext dbContext = scopedProvider.GetRequiredService<ApplicationDbContext>();
            
            if (dbContext.Database.IsSqlServer())
            {
                app.Logger.LogInformation("Applying pending migrations...");
                await dbContext.Database.MigrateAsync();
                app.Logger.LogInformation("Database migrations applied successfully");
            }
            else
            {
                app.Logger.LogWarning("Database provider is not SQL Server, skipping migrations");
            }

            await ApplicationDbContextSeed.InitializeDatabaseAsync(dbContext, app.Logger);
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "An error occurred while applying database migrations. Error: {ErrorMessage}", ex.Message);
            throw;
        }
    }
}
