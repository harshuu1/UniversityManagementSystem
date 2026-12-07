using AutoMapper;
using DTOs.Report;
using Entities.Models.Report;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Report.Commands.ReportCommands;

namespace Application.Modules.Report.Handler
{
    public class CreateReportHandler(IReport repository,IMapper mapper,FileService fileService ) : IRequestHandler<CreateReportCommand, ReportDto>
    {
        private readonly IReport _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;

        public async Task<ReportDto> Handle(
            CreateReportCommand request,
            CancellationToken cancellationToken)
        {
            var report = request.Report;
            var httpRequest = request.Request;

            if (report.FormFile == null || report.FormFile.Length == 0)
                throw new ValidationException("Report file required.");

            if (await _repository.IsReportExistsAsync(request.Report.Name, 0))
            {
                throw new ValidationException(
                    $"Report with name '{request.Report.Name}' already exists."
                );
            }

            // Handle Role ID List logic from old code
            report.RoleIdList ??= new List<int>();

            if (!report.RoleIdList.Any() && httpRequest.Form.ContainsKey("RoleIdList"))
            {
                var roles = httpRequest.Form["RoleIdList"].ToString().Split(',');
                foreach (var role in roles)
                {
                    if (int.TryParse(role, out int roleId))
                        report.RoleIdList.Add(roleId);
                }
            }

            var roleKeys = httpRequest.Form.Keys.Where(k => k.StartsWith("RoleIdList["));
            if (roleKeys.Any())
            {
                report.RoleIdList.Clear();
                foreach (var key in roleKeys.OrderBy(k => k))
                {
                    if (int.TryParse(httpRequest.Form[key], out int roleId))
                        report.RoleIdList.Add(roleId);
                }
            }

            var uploadResult = await _fileService.UploadFile(
              report.FormFile,
              "Reports",
              [".trdx", ".trdp"]
          );

            report.FileName = uploadResult.FileName;

            var entity = _mapper.Map<ReportModel>(report);
            var id = await _repository.Create(entity);

            if (id <= 0)
                throw new InvalidOperationException("Error creating report.");


            // Insert roles for report from old code
            foreach (var roleId in report.RoleIdList)
            {
                await _repository.InsertRolesForReport(id, roleId);
            }

            return await _repository.GetById(id);
        }
    }
}


