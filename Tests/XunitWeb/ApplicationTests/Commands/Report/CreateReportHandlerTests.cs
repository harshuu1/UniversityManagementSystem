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
    public class CreateReportHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateReportHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private IFormFile GetTestReportFile()
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"XunitReports","TestReport.trdp");

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            return new FormFile(stream, 0, stream.Length, "file", "TestReport.trdp");
        }

        #region 1 File Missing

        [Fact]
        public async Task CreateReport_WhenFileMissing_ThrowValidation()
        {
            var report = new ReportDto
            {
                Name = "Test Report",
                FormFile = null
            };

            var request = new DefaultHttpContext().Request;

            var command = new CreateReportCommand(report, request);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 2 Create Report Successfully

        [Fact]
        public async Task CreateReport_WhenValidRequest_ShouldCreateReport()
        {
            var formFile = GetTestReportFile();

            var report = new ReportDto
            {
                Name = "XUnit Report",
                ReportCategoryId = 1,
                FormFile = formFile,
                RoleIdList = new List<int> { 1 }
            };

            var httpRequest = new DefaultHttpContext().Request;
            httpRequest.Form = new FormCollection(
                new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                {
                    { "RoleIdList", "1" }
                });

            var command = new CreateReportCommand(report, httpRequest);

            var result = await _mediator.Send(command);

            Assert.NotNull(result);
            Assert.Equal("XUnit Report", result.Name);
        }

        #endregion

        #region 3 Duplicate Report Name

        [Fact]
        public async Task CreateReport_WhenDuplicateName_ThrowValidation()
        {
            var file = GetTestReportFile();
            var report = new ReportDto
            {
                Name = "Duplicate Report",
                ReportCategoryId = 1,
                FormFile = file,
                RoleIdList = new List<int> { 1 }
            };

            var request = new DefaultHttpContext().Request;

            // Create first report
            await _mediator.Send(new CreateReportCommand(report, request));

            // Try to create duplicate (same DTO)
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateReportCommand(report, request)));
        }

        #endregion

        #region 4 Name Required

        [Fact]
        public async Task CreateReport_NameEmpty_ThrowValidation()
        {
            var formFile = GetTestReportFile();

            var report = new ReportDto
            {
                Name = "",
                ReportCategoryId = 1,
                FormFile = formFile,
                RoleIdList = new List<int> { 1 }
            };

            var request = new DefaultHttpContext().Request;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(report);
                await _mediator.Send(new CreateReportCommand(report, request));
            });
        }

        #endregion

        #region 5 ReportCategoryId Required

        [Fact]
        public void CreateReport_ReportCategoryIdZero_ShouldFailDtoValidation()
        {
            var formFile = GetTestReportFile();
            var report = new ReportDto
            {
                Name = "Test Report",
                ReportCategoryId = 0,
                FormFile = formFile,
                RoleIdList = new List<int> { 1 }
            };

            Assert.Throws<ValidationException>(() => ValidateDto(report));
        }

        #endregion
    }
}