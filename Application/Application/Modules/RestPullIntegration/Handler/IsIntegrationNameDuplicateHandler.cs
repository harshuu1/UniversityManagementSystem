using Application.Modules.RestPullIntegration.Queries;
using Interfaces;
using MediatR;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class IsIntegrationNameDuplicateHandler(IRestPullIntegration _repository)
                : IRequestHandler<RestPullIntegrationQueries.IsIntegrationNameDuplicateQuery, bool>
    {
        

        public async Task<bool> Handle(
            RestPullIntegrationQueries.IsIntegrationNameDuplicateQuery request,
            CancellationToken cancellationToken)
        {
            var allIntegrations = await _repository.GetAllIntegrations();

            return allIntegrations.Any(i =>
                i.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase) &&
                (!request.ExcludeId.HasValue || i.ID != request.ExcludeId.Value)
            );
        }
    }
}
