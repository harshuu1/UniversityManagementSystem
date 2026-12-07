using AutoMapper;
using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace Application.Modules.ExcelReportConfig.Handler
{
    public class CreateExcelReportConfigHandler( IExcelReportConfig repository, IMapper mapper) : IRequestHandler<CreateExcelReportConfigCommand, int>
    {
        private readonly IExcelReportConfig _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateExcelReportConfigCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Config.ReportName))
                throw new ValidationException("Report Name is required.");

            bool isDuplicate = await _repository.ValidateDuplicateReportName(
                request.Config.ReportName,
                0
            );

            if (isDuplicate)
                throw new InvalidOperationException(
                    $"Report '{request.Config.ReportName}' already exists.");

            if (request.Config.HeaderQueryId <= 0)
                throw new ValidationException("Header Query is required.");

            if (request.Config.HeaderFields == null || !request.Config.HeaderFields.Any())
                throw new ValidationException("At least one Header Field must be selected.");

            var model = _mapper.Map<ExcelReportConfigModel>(request.Config);

            model.CREATEDDATE = DateTime.UtcNow;

            return await _repository.Create(model);
        }
    }

}