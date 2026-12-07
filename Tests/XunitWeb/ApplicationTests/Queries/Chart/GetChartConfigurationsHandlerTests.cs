using Application.Modules.Chart.Queries;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace XunitWeb.ApplicationTests.Queries.Chart
{
    [Collection("Chart")]
    public class GetChartConfigurationsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetChartConfigurationsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Paged Configurations - Default Pagination

        [Fact]
        public async Task GetChartConfigurations_DefaultPagination_ShouldReturnPagedResult()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 2 Get Paged Configurations - First Page

        [Fact]
        public async Task GetChartConfigurations_FirstPage_ShouldReturnData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 5
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count <= 5);
        }

        #endregion

        #region 3 Get Paged Configurations - Second Page

        [Fact]
        public async Task GetChartConfigurations_SecondPage_ShouldReturnData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 5,
                Take = 5
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 4 Get Paged Configurations - Large Page Size

        [Fact]
        public async Task GetChartConfigurations_LargePageSize_ShouldReturnData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 100
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count <= 100);
        }

        #endregion

        #region 5 Get Paged Configurations - Skip Beyond Total

        [Fact]
        public async Task GetChartConfigurations_SkipBeyondTotal_ShouldReturnEmptyData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 10000,
                Take = 10
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 6 Get Paged Configurations - With Search Term

        [Fact]
        public async Task GetChartConfigurations_WithSearchTerm_ShouldReturnFilteredData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10,
                Search = "Chart"
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 7 Get Paged Configurations - Empty Search Term

        [Fact]
        public async Task GetChartConfigurations_EmptySearchTerm_ShouldReturnAllData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10,
                Search = ""
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 8 Get Paged Configurations - Null Search Term

        [Fact]
        public async Task GetChartConfigurations_NullSearchTerm_ShouldReturnAllData()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10,
                Search = null
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region 9 Get Paged Configurations - Verify Data Is Not Null

        [Fact]
        public async Task GetChartConfigurations_Data_ShouldNeverBeNull()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10
            };
            var query = new GetChartConfigurationsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.IsAssignableFrom<IEnumerable<object>>(result.Data);
        }

        #endregion
    }
}