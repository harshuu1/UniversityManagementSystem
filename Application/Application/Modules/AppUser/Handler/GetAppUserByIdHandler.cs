using DTOs.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace Application.Modules.AppUser.Handler;

public class GetAppUserByIdHandler(IAppUser repository) : IRequestHandler<GetAppUserByIdQuery, AppUserDTO?>
{
    public async Task<AppUserDTO?> Handle(GetAppUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await repository.GetAppUserById(request.Id);
    }
}