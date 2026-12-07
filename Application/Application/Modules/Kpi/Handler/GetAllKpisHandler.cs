using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Models.Kpi;
using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace Application.Modules.Kpi.Handler
{
    public class GetAllKpisHandler(IKpi repository) : IRequestHandler<GetAllKpisQuery, List<KpiModel>>
    {
        private readonly IKpi _repository = repository;

        public async Task<List<KpiModel>> Handle(GetAllKpisQuery request, CancellationToken cancellationToken)
        {
            return (await _repository.GetAll()).ToList();
        }
    }
}
