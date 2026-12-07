using Application.Modules.ExcelReportConfig.Commands;
using Application.Modules.ExcelReportConfig.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ExcelReportConfig.Queries.ExcelReportConfigQueries;

namespace XunitWeb.ApplicationTests.Queries.ExcelReportConfiguration
{
    [Collection("ExcelReportConfig")]
    public class GetAllExcelReportConfigsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllExcelReportConfigsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        [Fact]
        public async Task GetAllConfigs_ShouldReturnList()
        {
            var result = await _mediator.Send(new GetAllExcelReportConfigsQuery());

            Assert.NotNull(result);
        }
    }
}
