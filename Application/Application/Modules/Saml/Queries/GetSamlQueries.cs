using Entities.Models.AppUser;
using MediatR;

namespace Application.Modules.Saml.Queries
{
    public class GetSamlQueries
    {
        public record CheckUserForSamlQueries(string Email) : IRequest<AppUserModel?>;
    }
}
