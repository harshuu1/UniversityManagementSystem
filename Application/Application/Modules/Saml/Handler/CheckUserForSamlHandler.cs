using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using static Application.Modules.Saml.Queries.GetSamlQueries;

namespace Application.Modules.Saml.Handler
{
    public class CheckUserForSamlHandler(IAppUser repository) : IRequestHandler<CheckUserForSamlQueries, AppUserModel?>
    {
        public async Task<AppUserModel?> Handle(CheckUserForSamlQueries request, CancellationToken cancellationToken)
        {
            return await repository.GetUserByEmail(request.Email);
        }
    }
}
