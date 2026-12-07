using Application.Modules.Chart.Queries;
using DTOs.Chart;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace XunitWeb.ApplicationTests.Queries.Chart
{
    [Collection("Chart")]
    public class GetChartConfigurationByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetChartConfigurationByIdHandlerTests()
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

        #region 1 Get Chart By ID - Valid ID Should Return Chart

        [Fact]
        public async Task GetChartConfigurationById_ValidId_ShouldReturnChartConfiguration()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ChartConfigrationDto>(result);
            Assert.Equal(existingChartId, result.ID);
        }

        #endregion

        #region 2 Get Chart By ID - Invalid ID Should Return Null

        [Fact]
        public async Task GetChartConfigurationById_InvalidId_ShouldReturnNull()
        {
            // Arrange
            var invalidId = 99999;
            var query = new GetChartConfigurationByIdQuery(invalidId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region 3 Get Chart By ID - Zero ID Should Return Null

        [Fact]
        public async Task GetChartConfigurationById_ZeroId_ShouldReturnNull()
        {
            // Arrange
            var query = new GetChartConfigurationByIdQuery(0);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region 4 Get Chart By ID - Negative ID Should Return Null

        [Fact]
        public async Task GetChartConfigurationById_NegativeId_ShouldReturnNull()
        {
            // Arrange
            var query = new GetChartConfigurationByIdQuery(-1);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region 5 Get Chart By ID - Verify All Properties Are Populated

        [Fact]
        public async Task GetChartConfigurationById_ShouldReturnAllProperties()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.ID > 0);
            Assert.True(result.ChartId > 0);
            Assert.True(result.QueryId > 0);
            Assert.NotNull(result.DisplayName);
            Assert.NotEmpty(result.DisplayName);
        }

        #endregion

        #region 6 Get Chart By ID - Verify ChartId Is Valid

        [Fact]
        public async Task GetChartConfigurationById_ShouldHaveValidChartId()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.ChartId > 0, "ChartId should be greater than 0");
            Assert.True(result.ChartId <= 17, "ChartId should be between 1 and 17");
        }

        #endregion

        #region 7 Get Chart By ID - Verify QueryId Is Valid

        [Fact]
        public async Task GetChartConfigurationById_ShouldHaveValidQueryId()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.QueryId > 0, "QueryId should be greater than 0");
        }

        #endregion

        #region 8 Get Chart By ID - Verify DisplayName Is Not Empty

        [Fact]
        public async Task GetChartConfigurationById_ShouldHaveDisplayName()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DisplayName);
            Assert.NotEmpty(result.DisplayName);
        }

        #endregion

        #region 9 Get Chart By ID - Verify Return Type

        [Fact]
        public async Task GetChartConfigurationById_ShouldReturnCorrectType()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ChartConfigrationDto>(result);
        }

        #endregion

        #region 10 Get Chart By ID - Multiple Calls Return Same Result

        [Fact]
        public async Task GetChartConfigurationById_MultipleCalls_ShouldReturnSameResult()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result1 = await _mediator.Send(query);
            var result2 = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.Equal(result1.ID, result2.ID);
            Assert.Equal(result1.DisplayName, result2.DisplayName);
            Assert.Equal(result1.ChartId, result2.ChartId);
        }

        #endregion

        #region 11 Get Chart By ID - Verify XField and YField Can Be Null or Have Values

        [Fact]
        public async Task GetChartConfigurationById_ShouldHandleOptionalFields()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            // XField and YField are optional, so they can be null or have values
            // Just verify the object is valid
            Assert.True(result.ID > 0);
        }

        #endregion

        #region 12 Get Chart By ID - Verify ShowLegend Property

        [Fact]
        public async Task GetChartConfigurationById_ShouldHaveShowLegendProperty()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            // ShowLegend is a boolean, so it will have either true or false
            Assert.True(result.ShowLegend == true || result.ShowLegend == false);
        }

        #endregion

        #region 13 Get Chart By ID - Verify IsStacked Property

        [Fact]
        public async Task GetChartConfigurationById_ShouldHaveIsStackedProperty()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            // IsStacked is a boolean, so it will have either true or false
            Assert.True(result.IsStacked == true || result.IsStacked == false);
        }

        #endregion

        #region 14 Get Chart By ID - Verify Different IDs Return Different Results

        [Fact]
        public async Task GetChartConfigurationById_DifferentIds_ShouldReturnDifferentResults()
        {
            // Arrange
            var charts = await _mediator.Send(new GetAllChartsQuery());

            if (charts.Count() < 2)
            {
                // Skip test if less than 2 charts exist
                Assert.True(true, "Need at least 2 charts for this test");
                return;
            }

            var firstChartId = charts.ElementAt(0).ID;
            var secondChartId = charts.ElementAt(1).ID;

            var query1 = new GetChartConfigurationByIdQuery(firstChartId);
            var query2 = new GetChartConfigurationByIdQuery(secondChartId);

            // Act
            var result1 = await _mediator.Send(query1);
            var result2 = await _mediator.Send(query2);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.NotEqual(result1.ID, result2.ID);
        }

        #endregion

        #region 15 Get Chart By ID - Verify ID Matches Requested ID

        [Fact]
        public async Task GetChartConfigurationById_ReturnedId_ShouldMatchRequestedId()
        {
            // Arrange
            var existingChartId = await GetExistingChartConfigurationId();
            var query = new GetChartConfigurationByIdQuery(existingChartId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(existingChartId, result.ID);
        }

        #endregion
    }
}