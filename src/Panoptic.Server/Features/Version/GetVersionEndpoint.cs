using Microsoft.AspNetCore.Http.HttpResults;

namespace Panoptic.Server.Features.Version;

/// <summary>The version of the server. Public: the sign-in page shows it too.</summary>
internal static class GetVersionEndpoint
{
    public static IEndpointRouteBuilder MapGetVersion(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/version", Handle)
            .WithName("GetVersion")
            .WithSummary("Gets the version of the server.")
            .WithTags("System");

        return endpoints;
    }

    private static Ok<VersionResponse> Handle(ServerVersion version) =>
        TypedResults.Ok(new VersionResponse(version.Value));
}

/// <summary>The version of the server.</summary>
/// <param name="Version">A semantic version, such as <c>0.3.1</c>.</param>
internal sealed record VersionResponse(string Version);
