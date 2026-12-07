using System.ComponentModel.DataAnnotations;
using AutoMapper;
using DTOs.Report;
using Entities.Models.Report;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.Report.Commands.ReportCommands;

namespace Application.Modules.Report.Handler
{
    public class UpdateReportHandler(IReport repository, IMapper mapper,FileService fileService ) : IRequestHandler<UpdateReportCommand, ReportDto>
    {
        private readonly IReport _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;
        public async Task<ReportDto> Handle(UpdateReportCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetById(request.Report.ID);
            if (existing == null)
                throw new ValidationException("Report not found.");

            if (await _repository.IsReportExistsAsync(request.Report.Name, request.Report.ID))
            {
                throw new ValidationException(
                    $"Report with name '{request.Report.Name}' already exists."
                );
            }

            if (request.Report.FormFile is { Length: > 0 })
            {
                if (!string.IsNullOrEmpty(existing.FileName))
                {
                    _fileService.DeleteFile("Reports", existing.FileName);
                }

                var uploadResult = await _fileService.UploadFile(
                    request.Report.FormFile,
                    "Reports",
                    [".trdx", ".trdp"]
                );

                request.Report.FileName = uploadResult.FileName;
            }
            else
            {
                request.Report.FileName = existing.FileName;
            }

            var model = _mapper.Map<ReportModel>(request.Report);
            await _repository.Update(model);

            return await _repository.GetById(model.ID);
        }
    }
}

