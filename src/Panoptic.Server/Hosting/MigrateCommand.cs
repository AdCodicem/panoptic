using Panoptic.Organization;

namespace Panoptic.Server.Hosting;

/// <summary>
/// <c>Panoptic.Server migrate</c>: applies every module's pending migrations
/// and exits. Run once per deployment, before the server starts
/// (docs/adr/0013-database-migrations.md).
/// </summary>
internal static partial class MigrateCommand
{
    public const string Name = "migrate";

    public static bool IsRequested(string[] args) =>
        args is [var first, ..] && string.Equals(first, Name, StringComparison.Ordinal);

    public static async Task RunAsync(WebApplication app, CancellationToken cancellationToken)
    {
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Panoptic.Server.Migrate");
        var scope = app.Services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            // One line per module, in dependency order.
            Report(logger, "Organization", await scope.ServiceProvider
                .MigrateOrganizationModuleAsync(cancellationToken)
                .ConfigureAwait(false));
        }
    }

    private static void Report(ILogger logger, string module, IReadOnlyList<string> applied)
    {
        if (applied.Count == 0)
        {
            LogUpToDate(logger, module);
            return;
        }

        foreach (var migration in applied)
        {
            LogApplied(logger, module, migration);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Module}: applied migration {Migration}.")]
    private static partial void LogApplied(ILogger logger, string module, string migration);

    [LoggerMessage(Level = LogLevel.Information, Message = "{Module}: the database is up to date.")]
    private static partial void LogUpToDate(ILogger logger, string module);
}
