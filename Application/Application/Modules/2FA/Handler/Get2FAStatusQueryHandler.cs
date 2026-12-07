using DTOs.Auth2faDTO;
using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.Auth2FAQueries;

namespace Application.Modules.Auth.Handler;

public class Get2FAStatusQueryHandler(IAuth2FA auth2FA) : IRequestHandler<Get2FAStatusQuery, TwoFactorStatusDTO>
{
    public async Task<TwoFactorStatusDTO> Handle(Get2FAStatusQuery query, CancellationToken ct)
        => await auth2FA.Get2FAStatusAsync(query.UserId);
}