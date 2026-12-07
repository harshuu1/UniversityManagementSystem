using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTOs.Kpi;
using Entities.Models.Kpi;
using Interfaces;
using MediatR;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace Application.Modules.Kpi.Handler
{
    public class GetKpiUsageHandler(IKpi repository) : IRequestHandler<GetKpiUsageQuery, KpiUsageDto>
    {
        private readonly IKpi _repository = repository;

        public async Task<KpiUsageDto> Handle(GetKpiUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUsage(request.KpiId);
        }
    }
}
