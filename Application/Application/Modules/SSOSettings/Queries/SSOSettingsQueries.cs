using DTOs.SSOSettings;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOSettings;
using MediatR;

namespace Application.Modules.SSOSettings.Queries
{
    public class SSOSettingsQueries
    {
      

        public sealed record GetAllSSOSettingsQuery() : IRequest<IEnumerable<SSOSettingsModel>>;
     
        public sealed record GetSSOSettingsByIdQuery(int Id) : IRequest<SSOSettingsDto>;

        public sealed record GetSSOSettingsQuery(Request Request) : IRequest<Response>;
    }

}
