using Application.Modules.ExcelReportConfig.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace XunitWeb.ApplicationTests.Commands.ExcelReportConfiguration
{
    [Collection("ExcelReportConfig")]
    public class DeleteExcelReportConfigHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteExcelReportConfigHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> CreateRecord()
        {
            var dto = new ClientAdmin.Models.ExcelReportConfiguration.ExcelReportConfigDto
            {
                ReportName = "Delete_Test_" + Guid.NewGuid(),
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            return await _mediator.Send(new CreateExcelReportConfigCommand(dto));
        }

        [Fact]
        public async Task DeleteExcelReportConfig_Valid_ShouldSucceed()
        {
            var id = await CreateRecord();

            var result = await _mediator.Send(new DeleteExcelReportConfigCommand(id));

            Assert.True(result);
        }
    }
}
