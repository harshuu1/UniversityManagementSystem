using DTOs.DashboardProfiles;
using Interfaces;
using MediatR;
using static Application.Modules.DashboardProfile.Queries.DashboardProfileQueries;

namespace Application.Modules.DashboardProfile.Handler
{
    public class GetDashboardProfileByIdHandler(IDashboardProfile repository)
        : IRequestHandler<GetDashboardProfileByIdQuery, DashboardProfileDTO>
    {
        private readonly IDashboardProfile _repository = repository;

        public async Task<DashboardProfileDTO> Handle(GetDashboardProfileByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                throw new ApplicationException("Invalid DashboardProfile ID. ID must be greater than zero.");

            var result = await _repository.GetById(request.Id);

            if (result == null)
                throw new ApplicationException($"DashboardProfile not found for Id: {request.Id}");

            return result;
        }
    }
}
