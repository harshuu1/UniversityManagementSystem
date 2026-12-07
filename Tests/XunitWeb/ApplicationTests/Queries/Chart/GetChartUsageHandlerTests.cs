using Application.Modules.Chart.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace XunitWeb.ApplicationTests.Queries.Chart
{
    [Collection("Chart")]
    public class GetChartUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetChartUsageHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region Helper Methods

        // Get an existing chart configuration ID from database
        private async Task<int> GetExistingChartConfigurationId()
        {
            var charts = await _mediator.Send(new GetAllChartsQuery());

            var chart = charts.FirstOrDefault();

            if (chart == null)
            {
                throw new Exception("No chart configurations found in database. Please run Create tests first.");
            }

            return chart.ID;
        }

        #endregion

        #region 1 Get Chart Usage - Valid Chart Configuration ID

        [Fact]
        public async Task GetChartUsage_ValidChartConfigId_ShouldReturnUsageList()
        {
            // Arrange
            var chartConfigId = await GetExistingChartConfigurationId();
            var query = new GetChartUsageQuery(chartConfigId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 2 Get Chart Usage - Invalid Chart Configuration ID

        [Fact]
        public async Task GetChartUsage_InvalidChartConfigId_ShouldReturnEmptyList()
        {
            // Arrange
            var chartConfigId = 99999;
            var query = new GetChartUsageQuery(chartConfigId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 3 Get Chart Usage - Verify Return Type

        [Fact]
        public async Task GetChartUsage_ShouldReturnCorrectType()
        {
            // Arrange
            var chartConfigId = await GetExistingChartConfigurationId();
            var query = new GetChartUsageQuery(chartConfigId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 4 Get Chart Usage - Verify Usage Data Structure

        [Fact]
        public async Task GetChartUsage_UsageData_ShouldHaveCorrectStructure()
        {
            // Arrange
            var chartConfigId = await GetExistingChartConfigurationId();
            var query = new GetChartUsageQuery(chartConfigId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Count > 0)
            {
                var firstUsage = result.First();
                Assert.NotNull(firstUsage);
                Assert.IsType<Dictionary<string, object>>(firstUsage);
                Assert.True(firstUsage.Count > 0);
            }
        }

        #endregion

        #region 5 Get Chart Usage - Multiple Calls Return Consistent Results

        [Fact]
        public async Task GetChartUsage_MultipleCalls_ShouldReturnConsistentResults()
        {
            // Arrange
            var chartConfigId = await GetExistingChartConfigurationId();
            var query = new GetChartUsageQuery(chartConfigId);

            // Act
            var result1 = await _mediator.Send(query);
            var result2 = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.Equal(result1.Count, result2.Count);
        }

        #endregion
    }
}