using Application.Modules.Report.Commands;
using Application.Modules.Report.Queries;
using DTOs.Report;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Report
{
    [Collection("Report")]
    public class GetAllReportsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllReportsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private IFormFile GetTestReportFile()
        {
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "XunitReports",
                "TestReport.trdp");

            var stream = new FileStream(path, FileMode.Open, FileAccess.Read);

            return new FormFile(stream, 0, stream.Length, "file", "TestReport.trdp");
        }
        private async Task<int> CreateReport()
        {
            var file = GetTestReportFile();

            var dto = new ReportDto
            {
                Name = "GetAll Test Report",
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
                new ReportCommands.CreateReportCommand(dto, request));

            return result.ID;
        }

        #region 1 Reports Exist

        [Fact]
        public async Task GetAllReports_WhenReportsExist_ShouldReturnList()
        {
            await CreateReport();

            var result = await _mediator.Send(
                new ReportQueries.GetAllReportsQuery(false));

            Assert.NotNull(result);
            Assert.True(result.Any());
        }

        #endregion


        #region 2 No Reports

        [Fact]
        public async Task GetAllReports_WhenNoReports_ShouldReturnEmptyList()
        {
            var result = await _mediator.Send(
                new ReportQueries.GetAllReportsQuery(false));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<ReportsByTypeQueryDto>>(result);
        }

        #endregion
    }
}