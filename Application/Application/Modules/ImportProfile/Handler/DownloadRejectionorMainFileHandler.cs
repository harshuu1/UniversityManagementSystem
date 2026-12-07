using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;


namespace Application.Modules.ImportProfile.Handler
{
    public class DownloadRejectionorMainFileHandler(IImportProfile repository) : IRequestHandler<DownloadRejectionOrMainFileCommand, IActionResult>
    {
        private readonly IImportProfile _repository = repository;

        public async Task<IActionResult> Handle(DownloadRejectionOrMainFileCommand request, CancellationToken cancellationToken)
        {
            var record = await _repository.DownloadFile(request.id);
            if (record == null)
                throw new KeyNotFoundException("Record not found.");

            if (string.IsNullOrWhiteSpace(record.FileName))
                throw new ArgumentException("File name is missing.");

            var contentType = GetContentType(record.FileName);

            return request.type.ToLower() switch
            {
                "rejected" when record.RejectFileContent != null =>
                    new FileContentResult(record.RejectFileContent, contentType)
                    {
                        FileDownloadName = record.FileName
                    },

                "main" when record.FileContent != null =>
                    new FileContentResult(record.FileContent, contentType)
                    {
                        FileDownloadName = record.FileName
                    },

                _ => new NotFoundResult()
            };
        }

        private string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".csv" => "text/csv",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".json" => "application/json",
                _ => "application/octet-stream"
            };
        }

    }
}
