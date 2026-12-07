using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using AutoMapper;
using static Application.Modules.ExcelReportConfig.Queries.ExcelReportConfigQueries;

namespace Application.Modules.ExcelReportConfig.Handler
{
    public class GetAllExcelReportConfigsHandler(IExcelReportConfig repository, IMapper mapper)
        : IRequestHandler<GetAllExcelReportConfigsQuery, List<ExcelReportConfigDto>>
    {
        private readonly IExcelReportConfig _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<List<ExcelReportConfigDto>> Handle(
            GetAllExcelReportConfigsQuery request,
            CancellationToken cancellationToken)
        {
            var models = await _repository.GetAll();

            return _mapper.Map<List<ExcelReportConfigDto>>(models);
        }
    }
}
