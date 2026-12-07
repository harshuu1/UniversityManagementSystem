using MediatR;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace Application.Modules.ExcelReportConfig.Handler
{
    public class DeleteExcelReportConfigHandler(IExcelReportConfig repository) : IRequestHandler<DeleteExcelReportConfigCommand, bool>
    {
        private readonly IExcelReportConfig _repository = repository;

        public async Task<bool> Handle(DeleteExcelReportConfigCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}