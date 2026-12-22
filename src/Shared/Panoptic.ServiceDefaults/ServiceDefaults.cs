using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Panoptic.ServiceDefaults;

/// <summary>
/// What every Panoptic service gets: OpenTelemetry traces, metrics and logs,
/// resilient outgoing HTTP calls and service discovery. It reads standard
/// configuration only (the <c>OTEL_*</c> variables), so a service behaves the
/// same under the development AppHost, docker-compose or Kubernetes.
/// </summary>
public static class ServiceDefaultsExtensions
{
    /// <summary>The path of the liveness probe: polled constantly, never traced.</summary>
    public const string LivenessPath = "/health/live";

    private const string OtlpEndpointVariable = "OTEL_EXPORTER_OTLP_ENDPOINT";

    /// <summary>Adds telemetry, resilience and service discovery to a service.</summary>
    /// <typeparam name="TBuilder">The type of the host builder.</typeparam>
    /// <param name="builder">The builder of the service.</param>
    /// <returns>The same builder.</returns>
    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.AddTelemetry();
        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults(static http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        return builder;
    }

    private static void AddTelemetry<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Logging.AddOpenTelemetry(static logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        var telemetry = builder.Services.AddOpenTelemetry()
            .WithMetrics(static metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddMeter("Npgsql"))
            .WithTracing(tracing => tracing
                .AddSource(builder.Environment.ApplicationName)
                .AddAspNetCoreInstrumentation(static options =>
                    options.Filter = static context =>
                        !context.Request.Path.StartsWithSegments(LivenessPath, StringComparison.OrdinalIgnoreCase))
                .AddHttpClientInstrumentation()
                // The PostgreSQL driver's own spans: one per command.
                .AddSource("Npgsql"));

        // Without a collector nothing is exported, and nothing fails.
        if (!string.IsNullOrWhiteSpace(builder.Configuration[OtlpEndpointVariable]))
        {
            telemetry.UseOtlpExporter();
        }
    }
}
