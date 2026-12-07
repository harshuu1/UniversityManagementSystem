using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.Document;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Document.Commands.DocumentCommands;

namespace Application.Modules.Document.Handler
{
    public class CreateDocumentHandler(IDocument repository,FileService fileService,IMapper mapper  ) : IRequestHandler<CreateDocumentCommand, int>
    {
        private readonly IMapper _mapper = mapper;
        private readonly IDocument _repository = repository;
        private readonly FileService _fileService = fileService;

        public async Task<int> Handle( CreateDocumentCommand request, CancellationToken cancellationToken)
        {
            if (request.Document == null)
                throw new ValidationException("Invalid document data.");

            if (request.Document.File == null || request.Document.File.Length == 0)
                throw new ValidationException("File is required.");

            if (await _repository.IsDocumentExistsAsync(request.Document.Name, 0))
            {
                throw new ValidationException(
                    $"Document with name '{request.Document.Name}' already exists."
                );
            }

            var uploadResult = await _fileService.UploadFile(
                request.Document.File,
                "Documents",
                [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".docx", ".svg", ".webp", ".trdx", ".xlsx"]
            );

            var entity = _mapper.Map<DocumentModel>(request.Document);
            entity.FileName = uploadResult.FileName;
            entity.FilePath = uploadResult.FullPath;

            return await _repository.Create(entity);
        }
    }
}
