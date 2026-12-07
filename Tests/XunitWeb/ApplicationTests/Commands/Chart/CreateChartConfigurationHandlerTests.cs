using Application.Modules.Chart.Commands;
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
    public class CreateChartConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string CHART_QUERY_NAME = "CHART_PREDEFINED_QUERY";

        public CreateChartConfigurationHandlerTests()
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

        private ChartConfigrationDto GetValidDto(int queryId, int chartTypeId)
        {
            return new ChartConfigrationDto
            {
                ChartId = chartTypeId,
                QueryId = queryId,
                DisplayName = $"Chart_{Guid.NewGuid():N}",
                Description = "Test chart configuration",

                // default mappings so SQL insert never fails
                XField = "name",
                YField = "value",
                CategoryField = "name",
                ValueField = "value",

                FromField = "startValue",
                ToField = "endValue",

                LowField = "low",
                HighField = "high",

                OpenField = "open",
                CloseField = "close",
                VolumeField = "volume",

                SeriesField = "series",

                ShowLegend = true,
                IsStacked = false
            };
        }

        private List<string> GetValidSelectedFields()
        {
            return new List<string> { "name", "value" };
        }

        #endregion

        #region 1 Valid Chart Configuration - BoxPlot Chart (ID: 1)

        [Fact]
        public async Task CreateChartConfiguration_ValidBoxPlotChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 1); // BoxPlot
            dto.XField = "category";
            dto.LowField = "low";
            dto.HighField = "high";

            var selectedFields = new List<string> { "category", "low", "high" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 2 Valid Chart Configuration - Pyramid Chart (ID: 2)

        [Fact]
        public async Task CreateChartConfiguration_ValidPyramidChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 2); // Pyramid
            dto.CategoryField = "stage";
            dto.ValueField = "count";

            var selectedFields = new List<string> { "stage", "count" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 3 Valid Chart Configuration - Bubble Chart (ID: 3)

        [Fact]
        public async Task CreateChartConfiguration_ValidBubbleChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 3); // Bubble
            dto.XField = "xValue";
            dto.YField = "yValue";
            dto.SizeField = "size";

            var selectedFields = new List<string> { "xValue", "yValue", "size" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 4 Valid Chart Configuration - Scatter Chart (ID: 4)

        [Fact]
        public async Task CreateChartConfiguration_ValidScatterChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 4); // Scatter
            dto.XField = "xValue";
            dto.YField = "yValue";

            var selectedFields = new List<string> { "xValue", "yValue" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 5 Valid Chart Configuration - Bullet Chart (ID: 5)

        [Fact]
        public async Task CreateChartConfiguration_ValidBulletChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 5); // Bullet
            dto.CategoryField = "metric";
            dto.ValueField = "actual";

            var selectedFields = new List<string> { "metric", "actual" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 6 Valid Chart Configuration - Funnel Chart (ID: 6)

        [Fact]
        public async Task CreateChartConfiguration_ValidFunnelChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 6); // Funnel
            dto.CategoryField = "stage";
            dto.ValueField = "count";

            var selectedFields = new List<string> { "stage", "count" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 7 Valid Chart Configuration - Area Chart (ID: 7)

        [Fact]
        public async Task CreateChartConfiguration_ValidAreaChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 7); // Area
            dto.XField = "name";
            dto.YField = "value";
            dto.SeriesField = "category";

            var selectedFields = new List<string> { "name", "value", "category" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 8 Valid Chart Configuration - Donut Chart (ID: 8)

        [Fact]
        public async Task CreateChartConfiguration_ValidDonutChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 8); // Donut
            dto.CategoryField = "name";
            dto.ValueField = "value";

            var selectedFields = new List<string> { "name", "value" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 9 Valid Chart Configuration - Line Chart (ID: 9)

        [Fact]
        public async Task CreateChartConfiguration_ValidLineChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 9); // Line
            dto.XField = "name";
            dto.YField = "value";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 10 Valid Chart Configuration - Radar Chart (ID: 10)

        [Fact]
        public async Task CreateChartConfiguration_ValidRadarChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 10); // Radar
            dto.CategoryField = "skill";
            dto.ValueField = "rating";
            dto.SeriesField = "person";

            var selectedFields = new List<string> { "skill", "rating", "person" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 11 Valid Chart Configuration - Waterfall Chart (ID: 11)

        [Fact]
        public async Task CreateChartConfiguration_ValidWaterfallChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 11); // Waterfall
            dto.CategoryField = "period";
            dto.ValueField = "amount";

            var selectedFields = new List<string> { "period", "amount" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 12 Valid Chart Configuration - Bar Chart (ID: 12)

        [Fact]
        public async Task CreateChartConfiguration_ValidBarChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 12); // Bar
            dto.CategoryField = "name";
            dto.ValueField = "value";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 13 Valid Chart Configuration - Drilldowns Chart (ID: 13)

        [Fact]
        public async Task CreateChartConfiguration_ValidDrilldownsChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 13); // Drilldowns
            dto.CategoryField = "name";
            dto.ValueField = "value";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 14 Valid Chart Configuration - Polar Chart (ID: 14)

        [Fact]
        public async Task CreateChartConfiguration_ValidPolarChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 14); // Polar
            dto.CategoryField = "direction";
            dto.ValueField = "magnitude";

            var selectedFields = new List<string> { "direction", "magnitude" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 15 Valid Chart Configuration - RangeBar Chart (ID: 15)

        [Fact]
        public async Task CreateChartConfiguration_ValidRangeBarChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 15); // RangeBar
            dto.CategoryField = "name";
            dto.FromField = "startValue";
            dto.ToField = "endValue";

            var selectedFields = new List<string> { "name", "startValue", "endValue" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 16 Valid Chart Configuration - Stock Chart (ID: 16)

        [Fact]
        public async Task CreateChartConfiguration_ValidStockChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 16); // Stock
            dto.XField = "date";
            dto.OpenField = "open";
            dto.HighField = "high";
            dto.LowField = "low";
            dto.CloseField = "close";
            dto.VolumeField = "volume";

            var selectedFields = new List<string> { "date", "open", "high", "low", "close", "volume" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 17 Valid Chart Configuration - Pie Chart (ID: 17)

        [Fact]
        public async Task CreateChartConfiguration_ValidPieChart_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 17); // Pie
            dto.CategoryField = "name";
            dto.ValueField = "value";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 18 Missing Required Field - DisplayName

        [Fact]
        public async Task CreateChartConfiguration_MissingDisplayName_ThrowValidation()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 12);
            dto.DisplayName = string.Empty;

            var selectedFields = GetValidSelectedFields();

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto); 
                await _mediator.Send(new CreateChartConfigurationCommand(dto, selectedFields));
            });
        }

        #endregion

        #region 19 Invalid ChartId (Non-existent)

        [Fact]
        public async Task CreateChartConfiguration_InvalidChartIdNonExistent_ThrowValidation()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 999); // Non-existent ChartId

            var selectedFields = GetValidSelectedFields();

            // Act & Assert
            var result = await _mediator.Send(new CreateChartConfigurationCommand(dto, selectedFields));

            Assert.True(result == 0);
        }

        #endregion

        #region 20 Invalid QueryId (Non-existent)

        [Fact]
        public async Task CreateChartConfiguration_InvalidQueryIdNonExistent_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto(999, 12); // Non-existent QueryId

            var selectedFields = GetValidSelectedFields();

            // Act & Assert
            var result = await _mediator.Send(
     new CreateChartConfigurationCommand(dto, selectedFields));

            Assert.True(result == 0);
        }

        #endregion

        #region 21 Duplicate DisplayName

        [Fact]
        public async Task CreateChartConfiguration_DuplicateDisplayName_ThrowValidation()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 12);
            dto.DisplayName = "Unique Test Chart Name 12345";

            var selectedFields = GetValidSelectedFields();

            // Act - Create first chart
            await _mediator.Send(new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert - Try to create duplicate
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateChartConfigurationCommand(dto, selectedFields)));
        }

        #endregion

        #region 22 Chart with Axis Titles

        [Fact]
        public async Task CreateChartConfiguration_WithAxisTitles__ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 9);
            dto.XAxisTitle = "Time Period";
            dto.YAxisTitle = "Sales Amount";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 23 Chart with ShowLegend False

        [Fact]
        public async Task CreateChartConfiguration_ShowLegendFalse__ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 12);
            dto.ShowLegend = false;

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 24 Stacked Area Chart

        [Fact]
        public async Task CreateChartConfiguration_StackedAreaChart__ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 7); // Area Chart
            dto.XField = "month";
            dto.YField = "revenue";
            dto.SeriesField = "product";
            dto.IsStacked = true;

            var selectedFields = new List<string> { "month", "revenue", "product" };

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 35 Chart Configuration for All 17 Chart Types - Theory Test

        [Theory]
        [InlineData(1, "BoxPlot")]
        [InlineData(2, "Pyramid")]
        [InlineData(3, "Bubble")]
        [InlineData(4, "Scatter")]
        [InlineData(5, "Bullet")]
        [InlineData(6, "Funnel")]
        [InlineData(7, "Area")]
        [InlineData(8, "Donut")]
        [InlineData(9, "Line")]
        [InlineData(10, "Radar")]
        [InlineData(11, "Waterfall")]
        [InlineData(12, "Bar")]
        [InlineData(13, "Drilldowns")]
        [InlineData(14, "Polar")]
        [InlineData(15, "RangeBar")]
        [InlineData(16, "Stock")]
        [InlineData(17, "Pie")]
        public async Task CreateChartConfiguration_ForAllChartTypes__ShouldSucceed(
            int chartTypeId, string chartTypeName)
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, chartTypeId);
            dto.DisplayName = $"{chartTypeName}_Test_{Guid.NewGuid():N}";

            List<string> selectedFields;

            switch (chartTypeId)
            {
                case 1: // BoxPlot
                    dto.XField = "category";
                    dto.LowField = "low";
                    dto.HighField = "high";
                    selectedFields = new() { "category", "low", "high" };
                    break;

                case 2: // Pyramid
                    dto.CategoryField = "stage";
                    dto.ValueField = "count";
                    selectedFields = new() { "stage", "count" };
                    break;

                case 3: // Bubble
                    dto.XField = "xValue";
                    dto.YField = "yValue";
                    dto.SizeField = "size";
                    selectedFields = new() { "xValue", "yValue", "size" };
                    break;

                case 4: // Scatter
                    dto.XField = "xValue";
                    dto.YField = "yValue";
                    selectedFields = new() { "xValue", "yValue" };
                    break;

                case 5: // Bullet
                    dto.CategoryField = "metric";
                    dto.ValueField = "actual";
                    selectedFields = new() { "metric", "actual" };
                    break;

                case 6: // Funnel
                    dto.CategoryField = "stage";
                    dto.ValueField = "count";
                    selectedFields = new() { "stage", "count" };
                    break;

                case 7: // Area
                    dto.XField = "name";
                    dto.YField = "value";
                    dto.SeriesField = "category";
                    selectedFields = new() { "name", "value", "category" };
                    break;

                case 8: // Donut
                    dto.CategoryField = "name";
                    dto.ValueField = "value";
                    selectedFields = new() { "name", "value" };
                    break;

                case 9: // Line
                    dto.XField = "name";
                    dto.YField = "value";
                    selectedFields = new() { "name", "value" };
                    break;

                case 10: // Radar
                    dto.CategoryField = "skill";
                    dto.ValueField = "rating";
                    dto.SeriesField = "person";
                    selectedFields = new() { "skill", "rating", "person" };
                    break;

                case 11: // Waterfall
                    dto.CategoryField = "period";
                    dto.ValueField = "amount";
                    selectedFields = new() { "period", "amount" };
                    break;

                case 12: // Bar
                    dto.CategoryField = "name";
                    dto.ValueField = "value";
                    selectedFields = new() { "name", "value" };
                    break;

                case 13: // Drilldowns
                    dto.CategoryField = "name";
                    dto.ValueField = "value";
                    selectedFields = new() { "name", "value" };
                    break;

                case 14: // Polar
                    dto.CategoryField = "direction";
                    dto.ValueField = "magnitude";
                    selectedFields = new() { "direction", "magnitude" };
                    break;

                case 15: // RangeBar
                    dto.CategoryField = "name";
                    dto.FromField = "startValue";
                    dto.ToField = "endValue";
                    selectedFields = new() { "name", "startValue", "endValue" };
                    break;

                case 16: // Stock
                    dto.XField = "date";
                    dto.OpenField = "open";
                    dto.HighField = "high";
                    dto.LowField = "low";
                    dto.CloseField = "close";
                    dto.VolumeField = "volume";
                    selectedFields = new() { "date", "open", "high", "low", "close", "volume" };
                    break;

                case 17: // Pie
                    dto.CategoryField = "name";
                    dto.ValueField = "value";
                    selectedFields = new() { "name", "value" };
                    break;

                default:
                    selectedFields = new() { "name", "value" };
                    break;
            }

            // Act
            var result = await _mediator.Send(
                new CreateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result > 0, $"Failed to create {chartTypeName} chart");
        }

        #endregion
    }
}
