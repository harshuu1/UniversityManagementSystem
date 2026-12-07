using Application.Modules.Chart.Commands;
using Application.Modules.Chart.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Chart;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Commands.ChartCommands;

namespace XunitWeb.ApplicationTests.Commands.Chart
{
    [Collection("Chart")]
    public class DeleteChartConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string CHART_QUERY_NAME = "CHART_PREDEFINED_QUERY";

        public DeleteChartConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region Helper Methods

        private async Task<int> GetChartPredefinedQueryId()
        {
            var queries = await _mediator.Send(
                new PredefinedQueryQueries.GetAllPredefinedQueries(null));

            var query = queries.First(q => q.Name == CHART_QUERY_NAME);

            return query.ID;
        }

        // Get existing chart configuration ID from database
        private async Task<int> GetExistingChartConfigurationId()
        {
            var charts = await _mediator.Send(new ChartQueries.GetAllChartsQuery());

            var chart = charts.FirstOrDefault();

            if (chart == null)
            {
                throw new Exception("No chart configurations found in database. Please run Create tests first.");
            }

            return chart.ID;
        }

        // Create a chart for deletion testing
        private async Task<int> CreateChartForDeletion()
        {
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 12, // Bar chart
                QueryId = queryId,
                DisplayName = $"DeleteTest_{TestDataGenerator.ChartConfigName()}",
                Description = "Chart created for deletion test",
                XField = "name",
                YField = "value",
                ShowLegend = true,
                IsStacked = false
            };

            var selectedFields = new List<string> { "name", "value" };

            return await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));
        }

        #endregion

        #region 1 Valid Delete - Delete Existing Chart

        [Fact]
        public async Task DeleteChartConfig_ValidId_ShouldSucceed()
        {
            // Arrange
            var chartId = await CreateChartForDeletion();

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Delete Non-existent Chart

        [Fact]
        public async Task DeleteChartConfig_InvalidId_ShouldFail()
        {
            // Arrange
            var command = new DeleteChartConfigurationCommand(99999);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region 3 Delete BoxPlot Chart

        [Fact]
        public async Task DeleteChartConfig_BoxPlot_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 1, // BoxPlot
                QueryId = queryId,
                DisplayName = $"DeleteBoxPlot_{TestDataGenerator.ChartConfigName()}",
                Description = "BoxPlot chart for deletion",
                XField = "category",
                LowField = "low",
                HighField = "high"
            };

            var selectedFields = new List<string> { "category", "low", "high" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 4 Delete Line Chart

        [Fact]
        public async Task DeleteChartConfig_Line_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 9, // Line
                QueryId = queryId,
                DisplayName = $"DeleteLine_{TestDataGenerator.ChartConfigName()}",
                Description = "Line chart for deletion",
                XField = "name",
                YField = "value"
            };

            var selectedFields = new List<string> { "name", "value" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 5 Delete Pie Chart

        [Fact]
        public async Task DeleteChartConfig_Pie_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 17, // Pie
                QueryId = queryId,
                DisplayName = $"DeletePie_{TestDataGenerator.ChartConfigName()}",
                Description = "Pie chart for deletion",
                CategoryField = "name",
                ValueField = "value"
            };

            var selectedFields = new List<string> { "name", "value" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 6 Delete Stock Chart

        [Fact]
        public async Task DeleteChartConfig_Stock_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 16, // Stock
                QueryId = queryId,
                DisplayName = $"DeleteStock_{TestDataGenerator.ChartConfigName()}",
                Description = "Stock chart for deletion",
                XField = "date",
                OpenField = "open",
                HighField = "high",
                LowField = "low",
                CloseField = "close"
            };

            var selectedFields = new List<string> { "date", "open", "high", "low", "close" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 7 Delete Bubble Chart

        [Fact]
        public async Task DeleteChartConfig_Bubble_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 3, // Bubble
                QueryId = queryId,
                DisplayName = $"DeleteBubble_{TestDataGenerator.ChartConfigName()}",
                Description = "Bubble chart for deletion",
                XField = "xValue",
                YField = "yValue",
                SizeField = "size"
            };

            var selectedFields = new List<string> { "xValue", "yValue", "size" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 8 Delete RangeBar Chart

        [Fact]
        public async Task DeleteChartConfig_RangeBar_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();

            var dto = new ChartConfigrationDto
            {
                ChartId = 15, // RangeBar
                QueryId = queryId,
                DisplayName = $"DeleteRangeBar_{TestDataGenerator.ChartConfigName()}",
                Description = "RangeBar chart for deletion",
                CategoryField = "name",
                FromField = "startValue",
                ToField = "endValue"
            };

            var selectedFields = new List<string> { "name", "startValue", "endValue" };
            var chartId = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            var command = new DeleteChartConfigurationCommand(chartId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 9 Delete Multiple Charts in Sequence

        [Fact]
        public async Task DeleteChartConfig_Multiple_ShouldSucceed()
        {
            // Arrange
            var chartId1 = await CreateChartForDeletion();
            var chartId2 = await CreateChartForDeletion();
            var chartId3 = await CreateChartForDeletion();

            // Act
            var result1 = await _mediator.Send(new DeleteChartConfigurationCommand(chartId1));
            var result2 = await _mediator.Send(new DeleteChartConfigurationCommand(chartId2));
            var result3 = await _mediator.Send(new DeleteChartConfigurationCommand(chartId3));

            // Assert
            Assert.True(result1);
            Assert.True(result2);
            Assert.True(result3);
        }

        #endregion

        #region 10 Delete Already Deleted Chart

        [Fact]
        public async Task DeleteChartConfig_AlreadyDeleted_ShouldFail()
        {
            // Arrange
            var chartId = await CreateChartForDeletion();

            // Delete once
            await _mediator.Send(new DeleteChartConfigurationCommand(chartId));

            // Act - Try to delete again
            var result = await _mediator.Send(new DeleteChartConfigurationCommand(chartId));

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}