using ExceptionHandling.Configuration;
using ExceptionHandling.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ExceptionHandling.Extensions;

/// <summary>
/// Extension methods for configuring exception handling services and middleware.
/// </summary>
public static class ExceptionHandlingExtensions
{
    /// <summary>
    /// Adds exception handling services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">Optional configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddExceptionHandling(
        this IServiceCollection services,
        Action<ExceptionHandlingOptions>? configureOptions = null)
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        // Configure options
        if (configureOptions != null)
        {
            services.Configure(configureOptions);
        }
        else
        {
            services.Configure<ExceptionHandlingOptions>(options => { });
        }

        return services;
    }

    /// <summary>
    /// Adds the exception handling middleware to the application pipeline.
    /// This should be called early in the pipeline to catch all exceptions.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The application builder for method chaining.</returns>
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
    {
        if (app == null)
        {
            throw new ArgumentNullException(nameof(app));
        }

        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }

    /// <summary>
    /// Adds exception handling services with development-friendly settings.
    /// Includes exception details and stack traces in responses.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddExceptionHandlingForDevelopment(this IServiceCollection services)
    {
        return services.AddExceptionHandling(options =>
        {
            options.IncludeExceptionDetails = true;
            options.IncludeStackTrace = true;
            options.LogExceptions = true;
            options.UseProblemDetails = true;
        });
    }

    /// <summary>
    /// Adds exception handling services with production-friendly settings.
    /// Does not include sensitive exception details in responses.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddExceptionHandlingForProduction(this IServiceCollection services)
    {
        return services.AddExceptionHandling(options =>
        {
            options.IncludeExceptionDetails = false;
            options.IncludeStackTrace = false;
            options.LogExceptions = true;
            options.UseProblemDetails = true;
        });
    }
}
