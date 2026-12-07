using Application.Modules.Report.Commands;
using DTOs.Report;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Report.Commands.ReportCommands;

namespace XunitWeb.ApplicationTests.Commands.Report
{
    [Collection("Report")]
    public class DeleteReportHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteReportHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private IFormFile GetTestReportFile()
        {
            var content = new byte[] { 1, 2, 3, 4 }; // dummy file content
            var stream = new MemoryStream(content);

            return new FormFile(stream, 0, stream.Length, "file", "TestReport.trdp")
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/octet-stream"
            };
        }

        private async Task<int> CreateReport()
        {
            var file = GetTestReportFile();

            var dto = new ReportDto
            {
                Name = "Delete Test Report",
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

            var result = await _mediator.Send(
                new CreateReportCommand(dto, request));

            return result.ID;
        }

        #region 1 Report Not Found

        [Fact]
        public async Task DeleteReport_WhenReportNotFound_ShouldReturnFalse()
        {
            var result = await _mediator.Send(
                new DeleteReportCommand(int.MaxValue));

            Assert.False(result);
        }

        #endregion

        #region 2 Delete Report Successfully

        [Fact]
        public async Task DeleteReport_WhenValidId_ShouldDeleteReport()
        {
            var id = await CreateReport();

            var result = await _mediator.Send(
                new DeleteReportCommand(id));

            Assert.True(result);
        }

        #endregion
    }
}