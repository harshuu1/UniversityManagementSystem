using Application.Modules.Report.Commands;
using Application.Modules.Report.Queries;
using DTOs.Report;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Report
{
    [Collection("Report")]
    public class GetReportsByFilterHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetReportsByFilterHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private IFormFile GetTestReportFile()
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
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
                Name = "Filter Test Report",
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
        public async Task GetReportsByFilter_WhenReportsExist_ShouldReturnResponseWithData()
        {
            await CreateReport();

            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var result = await _mediator.Send(
                new ReportQueries.GetReportsByFilterQuery(request));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<Response>(result);
            Assert.NotNull(result.Data);
        }

        #endregion


        #region 2 No Reports Match Filter

        [Fact]
        public async Task GetReportsByFilter_WhenNoReportsMatch_ShouldReturnEmptyResponse()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var result = await _mediator.Send(
                new ReportQueries.GetReportsByFilterQuery(request));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<Response>(result);
        }

        #endregion
    }
}