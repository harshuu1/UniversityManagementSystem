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
    public class GetKpiByIdHandler(IKpi repository) : IRequestHandler<GetKpiByIdQuery, KpiDto?>
    {
        private readonly IKpi _repository = repository;

        public async Task<KpiDto?> Handle(GetKpiByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
