using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace Application.Modules.Auth.Handler;

public class IsPasswordExpiredHandler(IAuth repository) : IRequestHandler<IsPasswordExpiredQuery, bool>
{
    public async Task<bool> Handle(IsPasswordExpiredQuery request, CancellationToken cancellationToken) => await repository.IsPasswordExpired(request.UserId);
}
