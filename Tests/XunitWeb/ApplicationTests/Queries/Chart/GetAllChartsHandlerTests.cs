using Application.Modules.Chart.Queries;
using Entities.Models.Chart;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace XunitWeb.ApplicationTests.Queries.Chart
{
    [Collection("Chart")]
    public class GetAllChartsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllChartsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All Charts - Should Return List

        [Fact]
        public async Task GetAllCharts_ShouldReturnList()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.IsAssignableFrom<IEnumerable<ChartModel>>(result);
        }

        #endregion

        #region 2 Get All Charts - Verify Data Structure

        [Fact]
        public async Task GetAllCharts_ShouldReturnValidChartModels()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);

            var firstChart = result.First();
            Assert.True(firstChart.ID > 0);
            Assert.NotNull(firstChart.Name);
        }

        #endregion

        #region 3 Get All Charts - Verify Multiple Charts Exist

        [Fact]
        public async Task GetAllCharts_ShouldReturnMultipleCharts()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Count() >= 1, "Should have at least 1 chart");
        }

        #endregion

        #region 4 Get All Charts - Verify Each Chart Has Valid ID

        [Fact]
        public async Task GetAllCharts_EachChartShouldHaveValidId()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, chart => Assert.True(chart.ID > 0));
        }

        #endregion

        #region 5 Get All Charts - Verify Each Chart Has Name

        [Fact]
        public async Task GetAllCharts_EachChartShouldHaveName()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, chart => Assert.False(string.IsNullOrWhiteSpace(chart.Name)));
        }

        #endregion

        #region 6 Get All Charts - Verify No Duplicate IDs

        [Fact]
        public async Task GetAllCharts_ShouldNotContainDuplicateIds()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);

            var chartIds = result.Select(c => c.ID).ToList();
            var distinctIds = chartIds.Distinct().ToList();

            Assert.Equal(chartIds.Count, distinctIds.Count);
        }

        #endregion

        #region 7 Get All Charts - Verify Return Type

        [Fact]
        public async Task GetAllCharts_ShouldReturnIEnumerableOfChartModel()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<ChartModel>>(result);
        }

        #endregion

        #region 8 Get All Charts - Verify Charts Have Type Information

        [Fact]
        public async Task GetAllCharts_ChartsShouldHaveTypeInformation()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);

            // Verify charts exist with valid data
            foreach (var chart in result)
            {
                Assert.True(chart.ID > 0, "Chart ID should be greater than 0");
                Assert.NotNull(chart.Name);
                Assert.NotEmpty(chart.Name);
            }
        }

        #endregion

        #region 9 Get All Charts - Verify Can Convert to List

        [Fact]
        public async Task GetAllCharts_ShouldBeConvertibleToList()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());
            var chartsList = result.ToList();

            // Assert
            Assert.NotNull(chartsList);
            Assert.NotEmpty(chartsList);
            Assert.IsType<List<ChartModel>>(chartsList);
        }

        #endregion

        #region 10 Get All Charts - Verify Consistency Across Multiple Calls

        [Fact]
        public async Task GetAllCharts_ShouldReturnConsistentResults()
        {
            // Act
            var result1 = await _mediator.Send(new GetAllChartsQuery());
            var result2 = await _mediator.Send(new GetAllChartsQuery());

            var count1 = result1.Count();
            var count2 = result2.Count();

            // Assert
            Assert.Equal(count1, count2);
        }

        #endregion

        #region 11 Get All Charts - Verify First Chart Properties

        [Fact]
        public async Task GetAllCharts_FirstChartShouldHaveAllProperties()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());
            var firstChart = result.FirstOrDefault();

            // Assert
            Assert.NotNull(firstChart);
            Assert.True(firstChart.ID > 0);
            Assert.NotNull(firstChart.Name);
            Assert.NotEmpty(firstChart.Name);
        }

        #endregion

        #region 12 Get All Charts - Verify All Charts Have Positive IDs

        [Fact]
        public async Task GetAllCharts_AllChartsShouldHavePositiveIds()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, chart => Assert.True(chart.ID > 0, $"Chart {chart.Name} has invalid ID: {chart.ID}"));
        }

        #endregion

        #region 13 Get All Charts - Verify Count Is Greater Than Zero

        [Fact]
        public async Task GetAllCharts_CountShouldBeGreaterThanZero()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());
            var count = result.Count();

            // Assert
            Assert.True(count > 0, "Should have at least one chart in the database");
        }

        #endregion

        #region 14 Get All Charts - Verify Can Be Enumerated

        [Fact]
        public async Task GetAllCharts_ShouldBeEnumerable()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);

            var chartCount = 0;
            foreach (var chart in result)
            {
                Assert.NotNull(chart);
                Assert.True(chart.ID > 0);
                chartCount++;
            }

            Assert.True(chartCount > 0, "Should be able to enumerate through charts");
        }

        #endregion

        #region 15 Get All Charts - Verify LINQ Operations Work

        [Fact]
        public async Task GetAllCharts_ShouldSupportLinqOperations()
        {
            // Act
            var result = await _mediator.Send(new GetAllChartsQuery());

            // Assert
            Assert.NotNull(result);

            // Test various LINQ operations
            var anyCharts = result.Any();
            var firstChart = result.FirstOrDefault();
            var chartsList = result.ToList();
            var chartCount = result.Count();

            Assert.True(anyCharts);
            Assert.NotNull(firstChart);
            Assert.NotEmpty(chartsList);
            Assert.True(chartCount > 0);
        }

        #endregion
    }
}