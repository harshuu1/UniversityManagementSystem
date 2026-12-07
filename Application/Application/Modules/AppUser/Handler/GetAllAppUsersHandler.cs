using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class GetAllAppUsersHandler(IAppUser repository) : IRequestHandler<GetAllAppUsersQuery, List<AppUserModel>>
{
    public async Task<List<AppUserModel>> Handle(GetAllAppUsersQuery request, CancellationToken cancellationToken) => [.. (await repository.GetAllAppUser())];
}
