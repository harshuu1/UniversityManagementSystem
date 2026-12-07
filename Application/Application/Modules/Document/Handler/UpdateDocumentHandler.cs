using AutoMapper;
using DocumentFormat.OpenXml.EMMA;
using Entities.Models.Document;
using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Document.Commands.DocumentCommands;

namespace Application.Modules.Document.Handler
{
    public class UpdateDocumentHandler(IDocument repository, FileService fileService,IMapper mapper ) : IRequestHandler<UpdateDocumentCommand, bool>
    {
        private readonly IDocument _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;


        public async Task<bool> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetById(request.Document.ID);
            if (existing == null)
                throw new ValidationException("Document not found.");

            var model = _mapper.Map<DocumentModel>(existing);
            model.Name = request.Document.Name;
            model.Description = request.Document.Description;

            if (await _repository.IsDocumentExistsAsync(request.Document.Name, request.Document.ID))
            {
                throw new ValidationException(
                    $"Document with name '{request.Document.Name}' already exists."
                );
            }

            if (request.Document.File is { Length: > 0 })
            {

                if (!string.IsNullOrEmpty(model.FileName))
                
                _fileService.DeleteFile("Documents", model.FileName);
            
                var uploadResult = await _fileService.UploadFile(
                    request.Document.File,
                    "Documents",
                    [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".docx", ".svg", ".webp", ".trdx", ".xlsx"]
                );

                model.FileName = uploadResult.FileName;
                model.FilePath = uploadResult.FullPath;
            }

            return await _repository.Update(model);
        }
    }
}



