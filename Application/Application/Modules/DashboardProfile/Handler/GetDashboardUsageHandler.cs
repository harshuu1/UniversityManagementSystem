using Interfaces;
using MediatR;
using static Application.Modules.DashboardProfile.Queries.DashboardProfileQueries;

namespace Application.Modules.DashboardProfile.Handler
{
    public class GetDashboardUsageHandler(IDashboardProfile repository) : IRequestHandler<GetDashboardUsageQuery, object>
    {
        private readonly IDashboardProfile _repository = repository;

        public async Task<object> Handle(GetDashboardUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUsage(request.DashboardId);
        }
    }

}
