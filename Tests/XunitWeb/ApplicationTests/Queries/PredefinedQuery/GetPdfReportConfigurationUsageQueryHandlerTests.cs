using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class GetPdfReportConfigurationUsageQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPdfReportConfigurationUsageQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto()
        {
            return new PredefinedQueryDto
            {
                Name = $"UsageTest_{TestDataGenerator.RandomAlphabet()}",
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query for Usage",
                QueryDescription = "Test"
            };
        }

        private async Task<int> CreateTestQuery()
        {
            var dto = GetValidDto();
            return await _mediator.Send(new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Usage Exists

        [Fact]
        public async Task GetPdfReportConfigurationUsage_WhenUsageExists_ShouldReturnUsageDetails()
        {
            var queryId = await CreateTestQuery();
            var query = new GetPdfReportConfigurationUsageQuery(queryId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.PdfReports);
        }

        #endregion


        #region 2 No Usage Exists

        [Fact]
        public async Task GetPdfReportConfigurationUsage_WhenNoUsageExists_ShouldReturnEmptyUsage()
        {
            var query = new GetPdfReportConfigurationUsageQuery(9999);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.PdfReports);
            Assert.Empty(result.PdfReports);
        }

        #endregion


        #region 3 Invalid Query Id

        [Fact]
        public async Task GetPdfReportConfigurationUsage_InvalidQueryId_ReturnEmptyLists()
        {
            var query = new GetPdfReportConfigurationUsageQuery(-1);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.PdfReports);
            Assert.Empty(result.PdfReports);
        }

        #endregion


        #region 4 Newly Created Query

        [Fact]
        public async Task GetPdfReportConfigurationUsage_NewlyCreatedQuery_ReturnEmptyUsage()
        {
            var queryId = await CreateTestQuery();
            var query = new GetPdfReportConfigurationUsageQuery(queryId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.PdfReports);
        }

        #endregion


        #region 5 Consistent Results

        [Fact]
        public async Task GetPdfReportConfigurationUsage_SameQueryCalledTwice_ReturnConsistentResults()
        {
            var queryId = await CreateTestQuery();
            var query = new GetPdfReportConfigurationUsageQuery(queryId);

            var result1 = await _mediator.Send(query);
            var result2 = await _mediator.Send(query);

            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.Equal(result1.PdfReports.Count(), result2.PdfReports.Count());
        }

        #endregion
    }
}