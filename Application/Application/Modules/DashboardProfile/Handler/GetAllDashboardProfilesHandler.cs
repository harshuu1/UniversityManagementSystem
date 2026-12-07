using Entities.Models.DashboardProfile;
using Interfaces;
using MediatR;
using static Application.Modules.DashboardProfile.Queries.DashboardProfileQueries;

namespace Application.Modules.DashboardProfile.Handler
{
    public class GetAllDashboardProfilesHandler(IDashboardProfile repository) : IRequestHandler<GetAllDashboardProfilesQuery, List<DashboardProfileModel>>
    {
        private readonly IDashboardProfile _repository = repository;

        public async Task<List<DashboardProfileModel>> Handle(GetAllDashboardProfilesQuery request, CancellationToken cancellationToken)
        {
            return (await _repository.GetAll()).ToList();
        }
    }
}
