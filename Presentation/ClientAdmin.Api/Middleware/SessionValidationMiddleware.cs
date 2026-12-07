using Interfaces;

namespace ClientAdmin.Api.Middleware
{
    public class SessionValidationMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, IAuth authRepository, ITokenRepository tokenRepo, IConfiguration configuration)
        {
            var backendUiUrl = configuration["BackendUiUrl"] ?? "";
            var uri = new Uri(backendUiUrl);
            var _uiPort = uri.Port.ToString();

            // Skip validation for login, logout, and public endpoints
            var path = context.Request.Path.Value?.ToLower() ?? "";
            var publicPaths = new[] { "/api/auth/login", "/api/auth/logout", "/swagger", "/health" };

            if (publicPaths.Any(p => path.StartsWith(p)))
            {
                await next(context);
                return;
            }

            // Check if SessionId cookie exists
            if (context.Request.Cookies.TryGetValue($"SessionId_{_uiPort}", out var sessionIdString) &&
                Guid.TryParse(sessionIdString, out var sessionId))
            {
                // Check if RememberMe cookie exists
                var rememberMeExists = context.Request.Cookies.TryGetValue($"RememberMe_{_uiPort}", out var rememberMeValue);
                var isRememberMeEnabled = rememberMeExists && bool.TryParse(rememberMeValue, out var rememberMe) && rememberMe;

                // Validate session in database
                var session = await authRepository.GetSessionByIdAsync(sessionId);

                // If session doesn't exist in database, allow the request to proceed
                // (This handles new database scenarios where sessions haven't been created yet)
                if (session == null || !session.IsActive || session.ExpiryDate < DateTime.UtcNow)
                {
                    // If RememberMe is true, allow login without showing error
                    if (isRememberMeEnabled)
                    {
                        await next(context);
                        return;
                    }

                    // Session invalid or expired - show error only if RememberMe is false
                    ClearAuthCookies(context.Response, _uiPort);
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Session expired. Please login again."
                    });
                    return;
                }

                // Validate JWT token from session
                bool isValidToken = await tokenRepo.IsValidTokenAsync(session.JwtToken!);

                if (!isValidToken)
                {
                    // JWT expired but session valid - refresh token
                    try
                    {
                        var user = await authRepository.GetUserByIdForRenewToken(session.UserId);
                        var isPasswordExpired = await authRepository.IsPasswordExpired(user.ID);
                        var newJwtToken = await authRepository.GenerateJwtToken(user, isPasswordExpired);
                        await authRepository.UpdateTokenAsync(sessionId, newJwtToken);
                        context.Request.Headers["Authorization"] = $"Bearer {newJwtToken}";
                    }
                    catch
                    {
                        await authRepository.InvalidateSessionAsync(sessionId);
                        ClearAuthCookies(context.Response, _uiPort);
                        context.Response.StatusCode = 401;
                        await context.Response.WriteAsJsonAsync(new { message = "Session expired. Please login again." });
                        return;
                    }
                }
                else
                {
                    context.Request.Headers["Authorization"] = $"Bearer {session.JwtToken}";
                }

                // Session and token are both valid - update last accessed time
                await authRepository.UpdateLastAccessedAsync(sessionId);

                // Set JWT token in Authorization header for downstream middleware
                context.Request.Headers["Authorization"] = $"Bearer {session.JwtToken}";

                // Store session info in HttpContext for controllers to use
                context.Items["SessionId"] = sessionId;
                context.Items["UserId"] = session.UserId;
                context.Items["RememberMe"] = session.RememberMe;
            }

            await next(context);
        }

        private static void ClearAuthCookies(HttpResponse response, string uiPort)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/"
            };

            response.Cookies.Delete($"SessionId_{uiPort}", cookieOptions);
            response.Cookies.Delete($"LastAccessedUrl_{uiPort}", cookieOptions);
            response.Cookies.Delete($"RememberMe_{uiPort}", cookieOptions);
        }
    }

    // Extension method for easy registration
    public static class SessionValidationMiddlewareExtensions
    {
        public static IApplicationBuilder UseSessionValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SessionValidationMiddleware>();
        }
    }
}