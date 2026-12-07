using AutoMapper;
using DTOs.PdfReportConfiguration;
using Entities.Models.PdfReportConfiguration;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class CreatePdfReportConfigurationHandler( IPdfReportConfiguration repository,IMapper mapper, FileService fileService ) : IRequestHandler<CreatePdfReportConfigurationCommand, int>
    {
        private readonly IPdfReportConfiguration _repository = repository;
        private readonly IMapper _mapper = mapper;
        private readonly FileService _fileService = fileService;

        public async Task<int> Handle(CreatePdfReportConfigurationCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto ?? throw new ValidationException(nameof(request.Dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ValidationException("Name is required.");

            if (dto.UploadReport == null || dto.UploadReport.Length == 0)
                throw new ValidationException("Report file is required.");

            // Duplicate check
            var duplicateDto = new CheckDuplicatePRCDto
            {
                Id = request.Dto.Id,
                Name = request.Dto.Name
            };

            if (await _repository.ExistsByName(duplicateDto))
            {
                throw new ValidationException(
                    $"Pdf Report Configuration with name '{duplicateDto.Name}' already exists."
                );
            }


            // MAIN PDF
            var uploadResult = await _fileService.UploadFile(
                dto.UploadReport,
                "Pdf Report",
                [".pdf"]
            );

            dto.UploadReportPath = uploadResult.FileName;

            var model = _mapper.Map<PdfReportConfigurationModel>(dto);

            // CONTINUATION PDF (optional)
            if (dto.UploadContinuationReport is { Length: > 0 })
            {
                var contResult = await _fileService.UploadFile(
                    dto.UploadContinuationReport,
                    "Pdf Report",
                    [".pdf"]
                );

                model.ContinuationReportFilePath = contResult.FileName;
            }

            return await _repository.Create(model);
        }
    }
}
