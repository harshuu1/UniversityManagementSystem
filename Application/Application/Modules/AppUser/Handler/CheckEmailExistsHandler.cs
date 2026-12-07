using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class CheckEmailExistsHandler(IAppUser repository) : IRequestHandler<CheckEmailExistsQuery, bool>
{
    public async Task<bool> Handle(CheckEmailExistsQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUserByEmail(request.Email);
        return user != null && user.ID != request.UserId;
    }
}
