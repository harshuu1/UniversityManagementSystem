using Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Modules.ReportCategory.Queries.ReportCategoryQueries;

namespace Application.Modules.ReportCategory.Handler
{
    public class GetCategoryUsageHandler(IReportCategory _repository) : IRequestHandler<GetCategoryUsageQuery, object>
    {
        public async Task<object> Handle(GetCategoryUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetCategoryUsage(request.CategoryId);
        }
    }
}
