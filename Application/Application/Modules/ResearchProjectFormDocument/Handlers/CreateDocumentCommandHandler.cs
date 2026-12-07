using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.ResearchProject;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.ResearchProjectFormDocument.Commands.ResearchProjectFormDocumentCommands;

namespace Application.Modules.ResearchProjectFormDocument.Handlers
{
    public class CreateDocumentHandler(IResearchProjectFormDocument repository, FileService fileService, IMapper mapper) : IRequestHandler<CreateDocumentCommand, int>
    {
        private readonly IResearchProjectFormDocument _repository = repository;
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

           var entity = _mapper.Map<ResearchProjectFormDocumentModel>(request.Document);
            entity.FileName = uploadResult.FileName;
            entity.FilePath = uploadResult.FullPath;

            return await _repository.Create(entity);
        }
    }
}
