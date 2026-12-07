using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Document.Commands.DocumentCommands;

namespace Application.Modules.Document.Handler
{
    public class DeleteDocumentHandler( IDocument repository, FileService fileService ) : IRequestHandler<DeleteDocumentCommand, bool>
    {
        private readonly IDocument _repository = repository;
        private readonly FileService _fileService = fileService;

        public async Task<bool> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _repository.GetById(request.Id);
            if (document == null || string.IsNullOrEmpty(document.FileName))
                return false;

            _fileService.DeleteFile("Documents", document.FileName);
            return await _repository.Delete(request.Id);
        }
    }
}
