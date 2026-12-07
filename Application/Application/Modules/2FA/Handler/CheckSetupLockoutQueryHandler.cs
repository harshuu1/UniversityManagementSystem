using MediatR;
using Services;
using static Application.Modules.Auth.Queries.Auth2FAQueries;

public class CheckSetupLockoutQueryHandler(TotpAttemptTracker attemptTracker)
    : IRequestHandler<CheckSetupLockoutQuery, CheckLockoutResult>
{
    public async Task<CheckLockoutResult> Handle(CheckSetupLockoutQuery q, CancellationToken ct)
    {
        var isLocked = await attemptTracker.IsSetupLockedOutAsync(q.UserId);
        if (!isLocked) return new CheckLockoutResult(false, 0);

        var secs = await attemptTracker.GetSetupLockoutSecondsRemainingAsync(q.UserId);
        return new CheckLockoutResult(true, secs);
    }
}