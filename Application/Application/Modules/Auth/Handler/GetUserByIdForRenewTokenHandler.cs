using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.Auth.Queries.AuthQueries;

namespace Application.Modules.Auth.Handler;

public class GetUserByIdForRenewTokenHandler(IAuth repository) : IRequestHandler<GetUserByIdForRenewTokenQuery, AppUserModel>
{
    public async Task<AppUserModel> Handle(GetUserByIdForRenewTokenQuery request, CancellationToken cancellationToken)
        => await repository.GetUserByIdForRenewToken(request.UserId);
}