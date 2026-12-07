using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using AutoMapper;
using static Application.Modules.ExcelReportConfig.Queries.ExcelReportConfigQueries;

namespace Application.Modules.ExcelReportConfig.Handler
{
    public class GetExcelReportConfigByIdHandler(IExcelReportConfig repository, IMapper mapper)
        : IRequestHandler<GetExcelReportConfigByIdQuery, ExcelReportConfigDto?>
    {
        private readonly IExcelReportConfig _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<ExcelReportConfigDto?> Handle(
            GetExcelReportConfigByIdQuery request,
            CancellationToken cancellationToken)
        {
            var model = await _repository.GetById(request.Id);
            if (model == null) return null;

            // AutoMapper converts Model → DTO
            return _mapper.Map<ExcelReportConfigDto>(model);
        }
    }
}
