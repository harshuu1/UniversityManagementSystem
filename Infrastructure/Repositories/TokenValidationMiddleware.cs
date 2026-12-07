using Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Repositories
{
    public class TokenValidationMiddleware(RequestDelegate next)
    {
        #region MEMBER VARIABLES

        private readonly RequestDelegate _next = next;

        #endregion

        #region InvokeAsync
        public async Task InvokeAsync(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (!string.IsNullOrEmpty(token))
            {
                using (var scope = context.RequestServices.CreateScope())
                {
                    var tokenRepo = scope.ServiceProvider.GetRequiredService<ITokenRepository>();
                    bool isValid = await tokenRepo.IsValidTokenAsync(token);
                    if (!isValid)
                    {
                        context.Response.StatusCode = 401; // Unauthorized
                        await context.Response.WriteAsync("Invalid or expired token.");
                        return;
                    }
                }
            }

            await _next(context);
        }
        #endregion
    }
}
