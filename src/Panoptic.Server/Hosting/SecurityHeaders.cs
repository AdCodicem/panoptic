using System.Security.Cryptography;

namespace Panoptic.Server.Hosting;

/// <summary>
/// The security headers of every response, and the nonce that lets the page
/// run its own scripts and styles and nothing else.
/// </summary>
internal static class SecurityHeaders
{
    private static readonly object NonceKey = new();

    /// <summary>Adds the headers to every response.</summary>
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(static (context, next) =>
        {
            var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
            context.Items[NonceKey] = nonce;

            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy = BuildContentSecurityPolicy(nonce);
            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            headers["Cross-Origin-Resource-Policy"] = "same-origin";
            headers["Permissions-Policy"] = "camera=(), geolocation=(), microphone=(), payment=(), usb=()";

            return next(context);
        });

    /// <summary>Gets the nonce of the current request.</summary>
    public static string GetNonce(HttpContext context) =>
        context.Items[NonceKey] as string
        ?? throw new InvalidOperationException("UseSecurityHeaders must run before the page is served.");

    /// <summary>
    /// Everything from the server's own origin only; scripts and style
    /// elements also need the request's nonce, so injected markup runs nothing.
    /// </summary>
    public static string BuildContentSecurityPolicy(string nonce) => string.Join(
        "; ",
        "default-src 'self'",
        $"script-src 'self' 'nonce-{nonce}'",
        $"style-src 'self' 'nonce-{nonce}'",
        "img-src 'self' data:",
        "font-src 'self'",
        "connect-src 'self'",
        "object-src 'none'",
        "base-uri 'self'",
        "form-action 'self'",
        "frame-ancestors 'none'");
}
