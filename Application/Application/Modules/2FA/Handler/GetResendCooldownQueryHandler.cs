using MediatR;
using Services;
using static Application.Modules.Auth.Queries.Auth2FAQueries;

public class GetResendCooldownQueryHandler(SetupResendCooldownCache cooldown)
    : IRequestHandler<GetResendCooldownQuery, int>
{
    public Task<int> Handle(GetResendCooldownQuery request, CancellationToken ct)
        => Task.FromResult(cooldown.GetCooldownRemaining(request.UserId));
}