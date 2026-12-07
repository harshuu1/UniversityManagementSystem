using MediatR;
using Services;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class DeletePdfReportConfigurationHandler( IPdfReportConfiguration repository, FileService fileService) : IRequestHandler<DeletePdfReportConfigurationCommand, bool>
    {
        private readonly IPdfReportConfiguration _repository = repository;
        private readonly FileService _fileService = fileService;

        public async Task<bool> Handle(DeletePdfReportConfigurationCommand request, CancellationToken cancellationToken)
        {
            var report = await _repository.GetById(request.Id)
                ?? throw new KeyNotFoundException("PdfReportConfiguration not found.");
            if (!string.IsNullOrEmpty(report.UploadReportPath))
            { 

            _fileService.DeleteFile("Pdf Report", report.UploadReportPath);
            }
            if (!string.IsNullOrEmpty(report.ContinuationReportFilePath))
            {
                _fileService.DeleteFile("Pdf Report", report.ContinuationReportFilePath);
            }

            return await _repository.Delete(request.Id);
        }
    }
}





