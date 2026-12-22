using System.Net.Mime;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

namespace Panoptic.Server.Hosting;

/// <summary>
/// Serves the built web interface from the web root: hashed assets as static
/// files, and the page itself for every other route the interface owns.
/// </summary>
internal static class WebInterface
{
    /// <summary>The placeholder the interface's build leaves where the request's nonce goes.</summary>
    public const string NoncePlaceholder = "__CSP_NONCE__";

    private const string IndexFile = "index.html";

    private static readonly string[] ServerPrefixes = ["/api", "/health", "/openapi"];

    /// <summary>Serves the files of the web root; the hashed ones can be cached forever.</summary>
    public static IApplicationBuilder UseWebInterfaceFiles(this IApplicationBuilder app) =>
        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = static context =>
            {
                var immutable = context.Context.Request.Path.StartsWithSegments("/assets", StringComparison.Ordinal);
                context.Context.Response.Headers.CacheControl = immutable
                    ? "public, max-age=31536000, immutable"
                    : "no-cache";
            },
        });

    /// <summary>Answers every route the server does not own with the interface's page.</summary>
    public static IEndpointRouteBuilder MapWebInterface(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapFallback(ServePageAsync).ExcludeFromDescription();

        // The page by its file name too: an endpoint wins over the static
        // file, which would answer the page with its nonce placeholder.
        endpoints.MapMethods($"/{IndexFile}", [HttpMethods.Get, HttpMethods.Head], ServePageAsync)
            .ExcludeFromDescription();

        return endpoints;
    }

    private static async Task<IResult> ServePageAsync(HttpContext context, IWebHostEnvironment environment)
    {
        var isPageRequest = HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method);
        if (!isPageRequest || IsServerRoute(context.Request.Path))
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        var file = environment.WebRootFileProvider.GetFileInfo(IndexFile);
        if (!file.Exists)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: "The web interface is not part of this build.");
        }

        var page = await ReadAsync(file, context.RequestAborted).ConfigureAwait(false);
        context.Response.Headers[HeaderNames.CacheControl] = "no-cache";

        return TypedResults.Content(
            page.Replace(NoncePlaceholder, SecurityHeaders.GetNonce(context), StringComparison.Ordinal),
            MediaTypeNames.Text.Html);
    }

    private static bool IsServerRoute(PathString path) =>
        ServerPrefixes.Any(prefix => path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase));

    private static async Task<string> ReadAsync(IFileInfo file, CancellationToken cancellationToken)
    {
        var stream = file.CreateReadStream();
        await using (stream.ConfigureAwait(false))
        {
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
