using Application.Modules.ExcelReportConfig.Commands;
using Application.Modules.ExcelReportConfig.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;
using static Application.Modules.ExcelReportConfig.Queries.ExcelReportConfigQueries;

namespace XunitWeb.ApplicationTests.Queries.ExcelReportConfiguration
{
    [Collection("ExcelReportConfig")]
    public class GetExcelReportConfigByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetExcelReportConfigByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> CreateRecord()
        {
            var dto = new ClientAdmin.Models.ExcelReportConfiguration.ExcelReportConfigDto
            {
                ReportName = "GetById_Test_" + Guid.NewGuid(),
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            return await _mediator.Send(new CreateExcelReportConfigCommand(dto));
        }

        [Fact]
        public async Task GetById_Valid_ShouldReturnData()
        {
            var id = await CreateRecord();

            var result = await _mediator.Send(new GetExcelReportConfigByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public async Task GetById_Invalid_ShouldReturnNull()
        {
            var result = await _mediator.Send(new GetExcelReportConfigByIdQuery(99999));

            Assert.Null(result);
        }
    }
}
