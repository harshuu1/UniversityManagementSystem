using Application.Modules.SSOConfiguration.Queries;
using Entities.Models.Response;
using Interfaces;
using MediatR;



namespace Application.Modules.SSOConfiguration.Handler
{
    public class GetSSOConfigurationHandler(ISSOConfiguration repository) : IRequestHandler<GetSSOConfigurationQuery, Response>
    {
        private readonly ISSOConfiguration _repository = repository;

        public async Task<Response> Handle(GetSSOConfigurationQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetSSOConfigurationAsync(request.Request);

        }
    }
}
