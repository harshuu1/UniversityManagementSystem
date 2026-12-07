using MediatR;
using Services;
using static Application.Modules.Auth.Queries.Auth2FAQueries;

public class CheckLockoutQueryHandler(TotpAttemptTracker attemptTracker) : IRequestHandler<CheckLockoutQuery, CheckLockoutResult>
{
    private readonly TotpAttemptTracker attemptTracker = attemptTracker;

    public async Task<CheckLockoutResult> Handle(CheckLockoutQuery q, CancellationToken ct)
    {
        var isLocked = await attemptTracker.IsLockedOutAsync(q.UserId);
        if (!isLocked) return new CheckLockoutResult(false, 0);

        var secs = await attemptTracker.GetLockoutSecondsRemainingAsync(q.UserId);
        return new CheckLockoutResult(true, secs);
    }
}