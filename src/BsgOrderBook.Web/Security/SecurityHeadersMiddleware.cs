using Microsoft.AspNetCore.Http;

namespace BsgOrderBook.Web.Security;

public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    private const string ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data:; font-src 'self'; connect-src 'self' ws: wss:; " +
        "frame-ancestors 'none'; base-uri 'self'; form-action 'self'";

    public async Task InvokeAsync(HttpContext context)
    {
        var responseHeaders = context.Response.Headers;

        responseHeaders.StrictTransportSecurity = "max-age=31536000; includeSubDomains";
        responseHeaders.XContentTypeOptions = "nosniff";
        responseHeaders.XFrameOptions = "DENY";
        responseHeaders["Referrer-Policy"] = "strict-origin-when-cross-origin";
        responseHeaders["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        responseHeaders["Content-Security-Policy"] = ContentSecurityPolicy;

        if (context.Request.Path.StartsWithSegments("/api"))
        {
            responseHeaders.CacheControl = "no-store";
        }

        await next(context);
    }
}
