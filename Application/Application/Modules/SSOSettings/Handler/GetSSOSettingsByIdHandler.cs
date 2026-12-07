using DTOs.SSOSettings;
using Interfaces;
using MediatR;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;

namespace Application.Modules.SSOSettings.Handler
{
    public class GetSSOSettingsByIdHandler(ISSOSettings repository)
      : IRequestHandler<GetSSOSettingsByIdQuery, SSOSettingsDto?>
    {
        private readonly ISSOSettings _repository = repository;

        public async Task<SSOSettingsDto?> Handle(
            GetSSOSettingsByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetByIdSSOSettings(request.Id);
        }
    }
}
