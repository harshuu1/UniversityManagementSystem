
//using System.IO;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Routing;
//using Serilog;

//public class EventLoggingMiddleware
//{
//    private readonly RequestDelegate _next;

//    public EventLoggingMiddleware(RequestDelegate next)
//    {
//        _next = next;
//    }

//    public async Task Invoke(HttpContext context)
//    {
//        var path = context.Request.Path.Value ?? "";
//        var method = context.Request.Method;

//        // Skip logging for Swagger, static files, etc.
//        if (path.StartsWith("/swagger") || path.EndsWith(".html") ||
//            path.EndsWith(".css") || path.EndsWith(".js"))
//        {
//            await _next(context);
//            return;
//        }

//        // Extract route data
//        var routeData = context.GetRouteData();
//        var controller = routeData?.Values["controller"]?.ToString() ?? "UnknownController";
//        var action = routeData?.Values["action"]?.ToString() ?? "UnknownAction";

//        string requestBody = string.Empty;

//        // Log JSON request body only
//        if (context.Request.ContentType?.Contains("application/json") == true && context.Request.ContentLength > 0)
//        {
//            context.Request.EnableBuffering();

//            using var reader = new StreamReader(
//                context.Request.Body,
//                Encoding.UTF8,
//                detectEncodingFromByteOrderMarks: false,
//                bufferSize: 1024,
//                leaveOpen: true);

//            requestBody = await reader.ReadToEndAsync();
//            context.Request.Body.Position = 0;
//        }

//        Log.Information("API Request | Controller: {Controller} | Action: {Action} | HttpVerb: {Method} | Body: {RequestBody}",
//                        controller, action, method, requestBody);

//        await _next(context);
//    }
//}
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Serilog;

public class EventLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public EventLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        var method = context.Request.Method;

        // Skip logging for Swagger, static files, etc.
        if (path.StartsWith("/swagger") || path.EndsWith(".html") ||
            path.EndsWith(".css") || path.EndsWith(".js"))
        {
            await _next(context);
            return;
        }

        var routeData = context.GetRouteData();
        var controller = routeData?.Values["controller"]?.ToString() ?? "UnknownController";
        var action = routeData?.Values["action"]?.ToString() ?? "UnknownAction";

        string requestBody = string.Empty;
        string responseBody = string.Empty;

        // Read and log request body if JSON and has content
        if (context.Request.ContentType?.Contains("application/json") == true && context.Request.ContentLength > 0)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(
                context.Request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            requestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        // Backup original response body stream
        var originalBodyStream = context.Response.Body;

        try
        {
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            await _next(context);  // invoke next middleware (including MVC)

            // Read the response body stream
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            responseBody = await reader.ReadToEndAsync();

            // Reset the stream position and copy it back to original stream
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            await responseBodyMemoryStream.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }

        Log.Information(
            "API Request | Controller: {Controller} | Action: {Action} | HttpVerb: {Method} | RequestBody: {RequestBody} | ResponseBody: {ResponseBody}",
            controller, action, method, requestBody, responseBody);
    }
}
