using AutoMapper;
using DocumentFormat.OpenXml.EMMA;
using DTOs.PdfReportConfiguration;
using Entities.Models.PdfReportConfiguration;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class UpdatePdfReportConfigurationHandler( IPdfReportConfiguration repository,IMapper mapper,FileService fileService): IRequestHandler<UpdatePdfReportConfigurationCommand, bool>
    {
        public async Task<bool> Handle(UpdatePdfReportConfigurationCommand request, CancellationToken ct)
        {
            var dto = request.Dto ?? throw new ValidationException(nameof(request.Dto));

            if (dto.Id <= 0)
                throw new ValidationException("Invalid ID.");

            var existing = await repository.GetById(dto.Id)
                ?? throw new KeyNotFoundException("PdfReportConfiguration not found.");

            if (await repository.ExistsByName(new CheckDuplicatePRCDto { Id = dto.Id, Name = dto.Name }))
                throw new ValidationException($"PDF Report Configuration '{dto.Name}' already exists.");

            var model = mapper.Map<PdfReportConfigurationModel>(dto);

            // MAIN REPORT
            if (dto.UploadReport is { Length: > 0 })
            {
                if (!string.IsNullOrEmpty(existing.UploadReportPath))
                    fileService.DeleteFile("Pdf Report", existing.UploadReportPath);

                var uploadResult = await fileService.UploadFile(dto.UploadReport, "Pdf Report", [".pdf"]);
                model.UploadReportPath = uploadResult.FileName;
            }
            else
            {
                model.UploadReportPath = existing.UploadReportPath;
            }

            // CONTINUATION REPORT
            if (dto.UploadContinuationReport is { Length: > 0 })
            {
                if (!string.IsNullOrEmpty(existing.ContinuationReportFilePath))
                    fileService.DeleteFile("Pdf Report", existing.ContinuationReportFilePath);

                var contResult = await fileService.UploadFile(dto.UploadContinuationReport, "Pdf Report", [".pdf"]);
                model.ContinuationReportFilePath = contResult.FileName;
            }
            else if (string.IsNullOrWhiteSpace(dto.ContinuationReportFilePath))
            {
                model.ContinuationReportFilePath = null;
            }
            else
            {
                model.ContinuationReportFilePath = existing.ContinuationReportFilePath;
            }

            return await repository.Update(model);
        }
    }
}

