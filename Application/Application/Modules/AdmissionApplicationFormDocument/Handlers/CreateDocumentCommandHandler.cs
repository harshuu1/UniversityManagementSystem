using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.AdmissionApplication;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.AdmissionApplicationFormDocument.Commands.AdmissionApplicationFormDocumentCommands;

namespace Application.Modules.AdmissionApplicationFormDocument.Handlers
{
    public class CreateDocumentHandler(IAdmissionApplicationFormDocument repository, FileService fileService, IMapper mapper) : IRequestHandler<CreateDocumentCommand, int>
    {
        private readonly IAdmissionApplicationFormDocument _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
        {
            if (request.Document == null)
                throw new ValidationException("Invalid document data.");

            if (request.Document.File == null || request.Document.File.Length == 0)
                throw new ValidationException("File is required.");

            var uploadResult = await _fileService.UploadFile(
                request.Document.File,
                "Documents",
                new[] { ".pdf", ".doc", ".docx", ".png", ".jpg" }
            );

           var entity = _mapper.Map<AdmissionApplicationFormDocumentModel>(request.Document);
            entity.FileName = uploadResult.FileName;
            entity.FilePath = uploadResult.FullPath;

            return await _repository.Create(entity);
        }
    }
}
