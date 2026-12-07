using DTOs.ReportCategory;
using Entities.Models.ReportCategory;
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
    public class GetAllReportCategoriesHandler(IReportCategory _repository) : IRequestHandler<GetAllReportCategoriesQuery, IEnumerable<ReportCategoryDto>>
    {
        public async Task<IEnumerable<ReportCategoryDto>> Handle(GetAllReportCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }

    }
}
