using Application.Modules.Report.Commands;
using DTOs.Report;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Report.Commands.ReportCommands;

namespace XunitWeb.ApplicationTests.Commands.Report
{
    [Collection("Report")]
    public class UpdateReportHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateReportHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private IFormFile GetTestReportFile()
        {
            var filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "XunitReports",
                "TestReport.trdp");

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Test report file not found: {filePath}");

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FormFile(stream, 0, stream.Length, "file", "TestReport.trdp");
        }

        #region 1 Report Not Found

        [Fact]
        public async Task UpdateReport_WhenReportNotFound_ThrowValidation()
        {
            var report = new ReportDto
            {
                ID = int.MaxValue,
                Name = "Unknown Report"
            };

            var command = new UpdateReportCommand(report);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 2 Update Report Successfully

        [Fact]
        public async Task UpdateReport_WhenValidData_ShouldUpdateReport()
        {
            var file = GetTestReportFile();

            var createDto = new ReportDto
            {
                Name = $"Initial_{Guid.NewGuid():N}",  
                ReportCategoryId = 1,
                FormFile = file,
                RoleIdList = new List<int> { 1 }
            };

            var request = new DefaultHttpContext().Request;
            request.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
            { "RoleIdList", "1" }
                });

            var created = await _mediator.Send(
                new CreateReportCommand(createDto, request));

            var updateDto = new ReportDto
            {
                ID = created.ID,
                Name = $"Updated_{Guid.NewGuid():N}",  
                ReportCategoryId = created.ReportCategoryId,
                FileName = created.FileName
            };

            var result = await _mediator.Send(
                new UpdateReportCommand(updateDto));

            Assert.NotNull(result);
        }

        #endregion

        #region 3 Duplicate Report Name

        [Fact]
        public async Task UpdateReport_WhenDuplicateName_ThrowValidation()
        {
            var file = GetTestReportFile();

            var request = new DefaultHttpContext().Request;
            request.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
                    { "RoleIdList", "1" }
                });

            var report1 = await _mediator.Send(
                new CreateReportCommand(
                    new ReportDto
                    {
                        Name = "Report A",
                        ReportCategoryId = 1,
                        FormFile = file,
                        RoleIdList = new List<int> { 1 }
                    },
                    request));

            var report2 = await _mediator.Send(
                new CreateReportCommand(
                    new ReportDto
                    {
                        Name = "Report B",
                        ReportCategoryId = 1,
                        FormFile = GetTestReportFile(),
                        RoleIdList = new List<int> { 1 }
                    },
                    request));

            var update = new ReportDto
            {
                ID = report2.ID,
                Name = report1.Name
            };

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateReportCommand(update)));
        }

        #endregion

        #region 4 Update With New File

        [Fact]
        public async Task UpdateReport_WhenNewFileProvided_ShouldReplaceFile()
        {
            var file = GetTestReportFile();

            var request = new DefaultHttpContext().Request;
            request.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
                    { "RoleIdList", "1" }
                });

            var created = await _mediator.Send(
                new CreateReportCommand(
                    new ReportDto
                    {
                        Name = "File Update Report",
                        ReportCategoryId = 1,
                        FormFile = file,
                        RoleIdList = new List<int> { 1 }
                    },
                    request));

            var updateDto = new ReportDto
            {
                ID = created.ID,
                Name = "File Update Report",
                ReportCategoryId = created.ReportCategoryId,
                FormFile = GetTestReportFile()
            };

            var result = await _mediator.Send(
                new UpdateReportCommand(updateDto));

            Assert.NotNull(result);
            Assert.Equal(created.ID, result.ID);
        }

        #endregion

        #region 5 Name Required

        [Fact]
        public async Task UpdateReport_NameEmpty_ThrowValidation()
        {
            var file = GetTestReportFile();

            var request = new DefaultHttpContext().Request;
            request.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
            { "RoleIdList", "1" }
                });

            var created = await _mediator.Send(
                new CreateReportCommand(
                    new ReportDto
                    {
                        Name = "Initial Report",
                        ReportCategoryId = 1,
                        FormFile = file,
                        RoleIdList = new List<int> { 1 }
                    },
                    request));

            var updateDto = new ReportDto
            {
                ID = created.ID,
                Name = "",
                ReportCategoryId = created.ReportCategoryId
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(updateDto);
                await _mediator.Send(new UpdateReportCommand(updateDto));
            });
        }

        #endregion

        #region 6 ReportCategoryId Required

        [Fact]
        public async Task UpdateReport_ReportCategoryIdZero_ThrowValidation()
        {
            var file = GetTestReportFile();

            var request = new DefaultHttpContext().Request;
            request.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
            { "RoleIdList", "1" }
                });

            var created = await _mediator.Send(
                new CreateReportCommand(
                    new ReportDto
                    {
                        Name = $"Report_{Guid.NewGuid():N}",  
                        ReportCategoryId = 1,
                        FormFile = file,
                        RoleIdList = new List<int> { 1 }
                    },
                    request));

            var updateDto = new ReportDto
            {
                ID = created.ID,
                Name = $"Updated_{Guid.NewGuid():N}",  
                ReportCategoryId = 0
            };

            await Assert.ThrowsAsync<ValidationException>(() =>  
                _mediator.Send(new UpdateReportCommand(updateDto)));
        }

        #endregion
    }
}