using AutoMapper;
using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace Application.Modules.ExcelReportConfig.Handler
{
    public class UpdateExcelReportConfigHandler( IExcelReportConfig repository,IMapper mapper): IRequestHandler<UpdateExcelReportConfigCommand, bool>
    {
        private readonly IExcelReportConfig _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateExcelReportConfigCommand request, CancellationToken cancellationToken)
        {
            if (request.Config.Id <= 0)
                throw new ValidationException("Invalid Report Id.");

            if (string.IsNullOrWhiteSpace(request.Config.ReportName))
                throw new ValidationException("Report Name is required.");

            bool isDuplicate = await _repository.ValidateDuplicateReportName(
                request.Config.ReportName,
                request.Config.Id
            );

            if (isDuplicate)
                throw new InvalidOperationException(
                    $"Report '{request.Config.ReportName}' already exists.");

            if (request.Config.HeaderQueryId <= 0)
                throw new ValidationException("Header Query is required.");

            if (request.Config.HeaderFields == null || !request.Config.HeaderFields.Any())
                throw new ValidationException("At least one Header Field must be selected.");

            var model = _mapper.Map<ExcelReportConfigModel>(request.Config);

            return await _repository.Update(model);
        }
    }

}