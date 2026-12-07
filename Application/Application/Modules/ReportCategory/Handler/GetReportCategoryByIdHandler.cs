using DocumentFormat.OpenXml.Office2010.Excel;
using DTOs.ReportCategory;
using Entities.Models.AppSetting;
using Entities.Models.ReportCategory;
using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;
using static Application.Modules.ReportCategory.Queries.ReportCategoryQueries;

namespace Application.Modules.ReportCategory.Handler
{
    public class GetReportCategoryByIdHandler(IReportCategory _repository) : IRequestHandler<GetReportCategoryByIdQuery, ReportCategoryDto?>
    {
        public async Task<ReportCategoryDto?> Handle(GetReportCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetById(request.Id);
            if (result == null)
            {
                throw new KeyNotFoundException($"ReportCategory with ID {request.Id} was not found.");

            }
            return result;
        }
    }
}
