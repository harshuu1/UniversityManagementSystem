using Entities.Models.ReportCategory;
using Entities.Models.Response;
using Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;
using static Application.Modules.ReportCategory.Queries.ReportCategoryQueries;

namespace Application.Modules.ReportCategory.Handler
{
    public class GetReportCategoriesByFilterHandler(IReportCategory _repository) : IRequestHandler<GetReportCategoriesQuery, Response>
    {
        public async Task<Response> Handle(GetReportCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
