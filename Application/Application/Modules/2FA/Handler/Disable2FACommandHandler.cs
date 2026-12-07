using Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using static Application.Modules.Auth.Commands.Auth2FACommands;

namespace Application.Modules.Auth.Handler;

public class Disable2FACommandHandler(
    IAuth2FA auth2FA,
    ITwoFactorProvider twoFactorProvider,
    ILogger<Disable2FACommandHandler> logger) : IRequestHandler<Disable2FACommand>
{
    public async Task Handle(Disable2FACommand command, CancellationToken ct)
    {
        //  USER EXISTENCE CHECK 
        var user = await auth2FA.GetUserByIdAsync(command.UserId);
        if (user == null)
            throw new ApplicationException($"User {command.UserId} not found.");

        var totpSecret = await auth2FA.GetTotpSecretAsync(command.UserId);

        // Provider cleanup
        if (!string.IsNullOrEmpty(totpSecret))
        {
            try
            {
                await twoFactorProvider.DeleteUserAsync(totpSecret);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex,
                    "[2FA] Provider cleanup failed for user {UserId} — continuing with DB disable",
                    command.UserId);
            }
        }

        await auth2FA.DisableTwoFactorAsync(command.UserId);
        logger.LogInformation("[2FA] 2FA disabled for user {UserId}", command.UserId);
    }
}