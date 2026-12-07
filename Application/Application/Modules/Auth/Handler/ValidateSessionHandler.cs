using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace Application.Modules.Auth.Handler;

public class ValidateSessionHandler(IAuth repository) : IRequestHandler<ValidateSessionQuery, bool>
{
    public async Task<bool> Handle(ValidateSessionQuery request, CancellationToken cancellationToken) => await repository.ValidateSessionAsync(request.SessionId);
}
