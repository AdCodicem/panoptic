namespace Panoptic.Server.Hosting;

/// <summary>
/// <c>Panoptic.Server healthcheck</c>: asks the server running in the same
/// container whether it is ready, and exits with 0 when it is. The image has
/// no shell and no HTTP client, so its health check is this command.
/// </summary>
internal static class HealthcheckCommand
{
    public const string Name = "healthcheck";

    private const string PortsVariable = "ASPNETCORE_HTTP_PORTS";
    private const string DefaultPort = "8080";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(3);

    public static bool IsRequested(string[] args) =>
        args is [var first, ..] && string.Equals(first, Name, StringComparison.Ordinal);

    public static async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var ports = Environment.GetEnvironmentVariable(PortsVariable)?
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var port = ports is [var first, ..] ? first : DefaultPort;
        using var client = new HttpClient { Timeout = Timeout };

        try
        {
            using var response = await client
                .GetAsync(new Uri($"http://localhost:{port}/health/ready"), cancellationToken)
                .ConfigureAwait(false);

            return response.IsSuccessStatusCode ? 0 : 1;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return 1;
        }
    }
}
