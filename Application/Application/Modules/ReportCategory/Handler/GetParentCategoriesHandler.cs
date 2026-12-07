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
    public class GetParentCategoriesHandler(IReportCategory _repository) : IRequestHandler<GetParentCategoriesQuery, IEnumerable<ParentCategoryDto>>
    {
        public async Task<IEnumerable<ParentCategoryDto>> Handle(GetParentCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetParentCategories(request.CurrentId);
            
        }

    }
}
