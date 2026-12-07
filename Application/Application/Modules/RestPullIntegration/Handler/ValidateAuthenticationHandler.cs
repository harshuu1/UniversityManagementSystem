using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class ValidateAuthenticationHandler(IRestPullIntegration _repository)
                    : IRequestHandler<ValidateAuthenticationQuery, IActionResult>
    {
        public async Task<IActionResult> Handle(
            ValidateAuthenticationQuery request,
            CancellationToken cancellationToken)
        {
            var authRequest = request.Request
                              ?? throw new ValidationException("Request data is required.");

            if (string.IsNullOrWhiteSpace(authRequest.APIURL))
                throw new ArgumentException("API URL is required.");

            if (!IsValidUrl(authRequest.APIURL))
                throw new FormatException("Invalid API URL format.");

            var result = await _repository.ValidateAuthentication(authRequest);

            // Success: return the authentication result directly
            return new OkObjectResult(result);
        }

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
