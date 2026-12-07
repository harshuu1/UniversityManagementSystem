using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class GetRestPullIntegrationDetailByIdHandler(IRestPullIntegration _repository) : IRequestHandler<GetDetailByIdQuery, List<RestPullIntegrationDetailDto?>>
    {
        public async Task<List<RestPullIntegrationDetailDto?>> Handle(GetDetailByIdQuery request, CancellationToken cancellationToken)
        {
            return (List<RestPullIntegrationDetailDto?>)await _repository.GetDetailById(request.HeaderId);
        }
    }
}