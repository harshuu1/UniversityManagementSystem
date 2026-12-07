using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Report.Commands.ReportCommands;

namespace Application.Modules.Report.Handler
{
    public class DeleteReportHandler( IReport repository, FileService fileService ) : IRequestHandler<DeleteReportCommand, bool>
    {
        private readonly IReport _repository = repository;
        private readonly FileService _fileService = fileService;

        public async Task<bool> Handle(DeleteReportCommand request, CancellationToken cancellationToken)
        {
            var report = await _repository.GetById(request.Id);
            if (report == null)
                return false;
            if (!string.IsNullOrEmpty(report.FileName))
            {
                _fileService.DeleteFile("Reports", report.FileName);
            }
            return await _repository.Delete(request.Id);
        }
    }
}