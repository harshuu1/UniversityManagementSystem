using Entities.Models.SSOSettings;
using Interfaces;
using MediatR;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;

namespace Application.Modules.SSOSettings.Handler
{

    public class GetAllSSOSettingsHandler(ISSOSettings repository)
    : IRequestHandler<GetAllSSOSettingsQuery, IEnumerable<SSOSettingsModel>>
    {
        private readonly ISSOSettings _repository=repository;

        public async Task<IEnumerable<SSOSettingsModel>> Handle(
            GetAllSSOSettingsQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetAllSSOSettings();
        }
    }


}


