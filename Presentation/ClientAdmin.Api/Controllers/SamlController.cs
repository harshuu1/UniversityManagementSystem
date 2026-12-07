using ComponentSpace.Saml2;
using Entities.Models.AppUser;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static Application.Modules.AppUser.Queries.AppUserQueries;
using static Application.Modules.Auth.Commands.AuthCommands;
using static Application.Modules.Auth.Queries.AuthQueries;
using static Application.Modules.Saml.Queries.GetSamlQueries;
using Application.Modules.SSOConfiguration.Queries;


namespace ClientAdmin.Api.Controllers
{
    [Route("saml")]
    public class SamlController : ControllerBase
    {
        private readonly ISamlServiceProvider _saml;
        private readonly IConfiguration _configuration;
        private readonly SessionSettings _sessionSettings;

        private readonly ISender _sender;

        public SamlController(ISamlServiceProvider saml, IConfiguration configuration, IOptions<SessionSettings> sessionSettings, ISender sender)
        {
            _saml = saml;
            _configuration = configuration;
            _sessionSettings = sessionSettings.Value;
            _sender = sender;
        }

        /// <summary>
        /// Saml login Api.
        /// </summary>
        [HttpGet("login")]

        public async Task<IActionResult> Login(int id, string? returnUrl = null)
        {
            var backendUiUrl = _configuration["BackendUiUrl"] ?? "";
            try
            {
                var ssoConfig = await _sender.Send(new GetSSOConfigurationByIdQuery(id));
                if (ssoConfig == null)
                    return NotFound();
                if (ssoConfig == null || string.IsNullOrWhiteSpace(ssoConfig.IDPUrl) || !Uri.IsWellFormedUriString(ssoConfig.IDPUrl, UriKind.Absolute))
                    return Redirect($"{backendUiUrl}/Account/SsoProcessing?errorCode=InvalidIdp");

                var configurationName = $"SP-{ssoConfig.Id}";

                await _saml.SetConfigurationNameAsync(configurationName);
                await _saml.InitiateSsoAsync(ssoConfig.IDPUrl, returnUrl);

                return new EmptyResult();
            }
            catch (Exception)
            {
                return Redirect($"{backendUiUrl}/Account/SsoProcessing?errorCode=SsoFailed");
            }
        }
        /// <summary>
        /// ACS point Api.
        /// </summary>
        [HttpPost("acs")]
        public async Task<IActionResult> Acs()
        {
            var backendUiUrl = _configuration["BackendUiUrl"] ?? "";
            var uri = new Uri(backendUiUrl);
            var uiPort = uri.Port.ToString();
            try
            {
                var ssoResult = await _saml.ReceiveSsoAsync();
                var email = ssoResult.UserID;

                if (string.IsNullOrWhiteSpace(email))
                    return Redirect($"{backendUiUrl}/Account/SsoProcessing?errorCode=InvalidSso");
                // Fetch user by email
                //var user = await _appUser.GetUserByEmail(email); 
                
                var user = await _sender.Send(new CheckUserForSamlQueries(email));
                
                if (user == null)
                    return Redirect($"{backendUiUrl}/Account/SsoProcessing?errorCode=UserNotFound");
                if (!user.IsActive)
                    return Redirect($"{backendUiUrl}/Account/Index?errorCode=UserInactive");
                // Generate JWT token
                var jwtToken = await _sender.Send(new GenerateJwtTokenQuery(user, false));

                DateTime expiryDate = DateTime.UtcNow.AddMinutes(_sessionSettings.ShortSessionMinutes);

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers.UserAgent.ToString();

                var createSession = new CreateSessionParam
                {
                    UserId = user.ID,
                    JwtToken = jwtToken,
                    RememberMe = false,
                    ExpiryDate = expiryDate,
                    IpAddress = ipAddress,
                    UserAgent = userAgent
                };

                var session = await _sender.Send(new CreateSessionCommand(createSession));

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/",
                    Expires = expiryDate
                };

                Response.Cookies.Append($"SessionId_{uiPort}", session.SessionId.ToString(), cookieOptions);
                Response.Cookies.Append($"RememberMe_{uiPort}", "false", cookieOptions);
                Response.Cookies.Append($"LastAccessedUrl_{uiPort}", "/Notification/NotificationDisplay", cookieOptions);
                Response.Cookies.Append($"IsSsoUser_{uiPort}", "true", cookieOptions);
                
                return Redirect($"{backendUiUrl}/Account/SsoProcessing");
            }
            catch (Exception)
            {
                return Redirect($"{backendUiUrl}/Account/SsoProcessing?errorCode=UnexpectedError");
            }
        }
        [HttpPost("exchange-token")]
        public async Task<IActionResult> ExchangeToken()
        {
            var backendUiUrl = _configuration["BackendUiUrl"] ?? "";
            var uri = new Uri(backendUiUrl);
            var uiPort = uri.Port.ToString();

            if (!Request.Cookies.TryGetValue($"SessionId_{uiPort}", out var sessionIdString) ||
                !Guid.TryParse(sessionIdString, out var sessionId))
            {
                return Unauthorized(new { message = "No active session" });
            }

            var session = await _sender.Send(new GetSessionByIdQuery(sessionId));
            if (session == null || !session.IsActive || session.ExpiryDate < DateTime.UtcNow)
            {
                return Unauthorized(new { message = "Session expired" });
            }

            //var user = await _appUser.GetAppUserById(session.UserId);
            var user = await _sender.Send(new GetAppUserByIdQuery(session.UserId));
            if (user == null) return Unauthorized(new { message = "User not found" });

            return Ok(new
            {
                token = session.JwtToken,
                id = user.ID,
                firstName = user.FirstName,
                lastName = user.LastName,
                email = user.Email,
                roleId = user.RoleId,
                isPasswordExpired = user.IsPasswordExpired,
                isFirstPasswordChange = user.IsFirstPasswordChange
            });
        }
        //[HttpGet("slo")]
        [HttpPost("slo")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> SamlSingleLogout()
        {
            var backendUiUrl = _configuration["BackendUiUrl"] ?? "";
            var uri = new Uri(backendUiUrl);
            var uiPort = uri.Port.ToString();

            var sloResult = await _saml.ReceiveSloAsync();

            Response.Cookies.Delete($"IsSsoUser_{uiPort}");
            await HttpContext.SignOutAsync(); 

            // Redirect user back to UI
            if (!string.IsNullOrEmpty(sloResult.RelayState))
            {
                return Redirect(sloResult.RelayState);
            }

            return Redirect($"{backendUiUrl}/Account/Index");
        }
    }
}
