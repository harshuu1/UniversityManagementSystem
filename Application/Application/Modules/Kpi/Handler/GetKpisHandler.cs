using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace Application.Modules.Kpi.Handler
{
    public class GetKpisHandler(IKpi repository) : IRequestHandler<GetKpisQuery, Response>
    {
        private readonly IKpi _repository = repository;

        public async Task<Response> Handle(GetKpisQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
