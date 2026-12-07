using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace Application.Modules.Document.Handler
{
    public class DownloadDocumentHandler( FileService fileService) : IRequestHandler<DownloadDocumentQuery, (byte[] Content, string FileName)>
    {
        private readonly FileService _fileService = fileService;

        public async Task<(byte[] Content, string FileName)> Handle(
            DownloadDocumentQuery request,
            CancellationToken cancellationToken)
        {
            var bytes = await _fileService.GetFile("Documents", request.FileName);
            return (bytes, request.FileName); 
        }
    }
}
