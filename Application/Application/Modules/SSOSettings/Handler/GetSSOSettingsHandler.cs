
using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;



namespace Application.Modules.SSOConfiguration.Handler
{
    public class GetSSOSettingsHandler(ISSOSettings repository) : IRequestHandler<GetSSOSettingsQuery, Response>
    {
        private readonly ISSOSettings _repository = repository;

        public async Task<Response> Handle(GetSSOSettingsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetSSOSettings(request.Request);

        }
    }
}
