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
    public class UpdateChartConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string CHART_QUERY_NAME = "CHART_PREDEFINED_QUERY";

        public UpdateChartConfigurationHandlerTests()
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

        //  Get existing chart configuration ID from database (like KPI tests)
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

        private ChartConfigrationDto GetValidDto(int queryId, int chartTypeId)
        {
            return new ChartConfigrationDto
            {
                ChartId = chartTypeId,
                QueryId = queryId,
                DisplayName = TestDataGenerator.ChartConfigName(),
                Description = "Test chart configuration",
                XField = "name",
                YField = "value",
                ShowLegend = true,
                IsStacked = false
            };
        }

        private List<string> GetValidSelectedFields()
        {
            return new List<string> { "name", "value" };
        }

        #endregion

        #region 1 Valid Update - Update BoxPlot Chart

        [Fact]
        public async Task UpdateChartConfig_BoxPlot_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 1);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.Description = "Updated description";
            dto.LowField = "newLow";
            dto.HighField = "newHigh";

            var selectedFields = new List<string> { "name", "newLow", "newHigh" };

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Valid Update - Update Line Chart

        [Fact]
        public async Task UpdateChartConfig_Line_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 9);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.XAxisTitle = "Updated X Axis";
            dto.YAxisTitle = "Updated Y Axis";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 3 Valid Update - Update Bar Chart with ShowLegend

        [Fact]
        public async Task UpdateChartConfig_ShowLegend_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 12);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.ShowLegend = false; // Change to false

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 4 Valid Update - Update Area Chart with IsStacked

        [Fact]
        public async Task UpdateChartConfig_IsStacked_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 7);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.IsStacked = true; 

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 5 Valid Update - Update Stock Chart Fields

        [Fact]
        public async Task UpdateChartConfig_StockFields_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 16);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.XField = "updatedDate";
            dto.OpenField = "updatedOpen";
            dto.HighField = "updatedHigh";
            dto.LowField = "updatedLow";
            dto.CloseField = "updatedClose";

            var selectedFields = new List<string> { "updatedDate", "updatedOpen", "updatedHigh", "updatedLow", "updatedClose" };

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 6 Valid Update - Update ChartOptionsJson

        [Fact]
        public async Task UpdateChartConfig_OptionsJson_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 12);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.ChartOptionsJson = "{\"colors\":[\"#FF0000\",\"#00FF00\"],\"animation\":false}";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 7 Valid Update - Update Bubble Chart with SizeField

        [Fact]
        public async Task UpdateChartConfig_BubbleSize_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 3);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.XField = "newX";
            dto.YField = "newY";
            dto.SizeField = "newSize";

            var selectedFields = new List<string> { "newX", "newY", "newSize" };

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 8 Valid Update - Update RangeBar Chart Fields

        [Fact]
        public async Task UpdateChartConfig_RangeBarFields_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 15);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.CategoryField = "updatedCategory";
            dto.FromField = "updatedFrom";
            dto.ToField = "updatedTo";

            var selectedFields = new List<string> { "updatedCategory", "updatedFrom", "updatedTo" };

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 9 Valid Update - Update Pie Chart Description

        [Fact]
        public async Task UpdateChartConfig_Description_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 17);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.Description = "This is an updated description for the chart";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 10 Valid Update - Update Multiple Fields at Once

        [Fact]
        public async Task UpdateChartConfig_MultipleFields_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 9);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";
            dto.Description = "Updated description";
            dto.XAxisTitle = "Updated X";
            dto.YAxisTitle = "Updated Y";
            dto.ShowLegend = false;
            dto.ChartOptionsJson = "{\"theme\":\"dark\"}";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 11 Duplicate DisplayName

        [Fact]
        public async Task UpdateChartConfig_DuplicateName_ShouldFail()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var selectedFields = GetValidSelectedFields();

            var dto1 = GetValidDto(queryId, 12);
            dto1.DisplayName = "UniqueChartName_ABC123";
            await _mediator.Send(new CreateChartConfigurationCommand(dto1, selectedFields));

            var existingChartId = await GetExistingChartConfigurationId();

            var updateDto = GetValidDto(queryId, 12);
            updateDto.ID = existingChartId;
            updateDto.DisplayName = "UniqueChartName_ABC123";

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateChartConfigurationCommand(updateDto, selectedFields)));
        }

        #endregion

        #region 12 Update Non-existent Chart

        [Fact]
        public async Task UpdateChartConfig_InvalidId_ShouldFail()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var dto = GetValidDto(queryId, 12);
            dto.ID = 99999; 
            dto.DisplayName = TestDataGenerator.ChartConfigName();

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.False(result);
        }

        #endregion

        #region 13 Update with Empty DisplayName

        [Fact]
        public async Task UpdateChartConfig_EmptyName_ShouldFail()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 12);
            dto.ID = existingChartId;
            dto.DisplayName = string.Empty; 

            var selectedFields = GetValidSelectedFields();

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateChartConfigurationCommand(dto, selectedFields)));
        }

        #endregion

        #region 14 Update Chart Type (Change from One Type to Another)

        [Fact]
        public async Task UpdateChartConfig_ChangeType_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var existingChartId = await GetExistingChartConfigurationId();

            var dto = GetValidDto(queryId, 9);
            dto.ID = existingChartId;
            dto.DisplayName = $"Updated_{TestDataGenerator.ChartConfigName()}";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 15 Update Same DisplayName (No Change)

        [Fact]
        public async Task UpdateChartConfig_SameName_ShouldSucceed()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var charts = await _mediator.Send(new ChartQueries.GetAllChartsQuery());
            var existingChart = charts.First();

            var dto = GetValidDto(queryId, 12);
            dto.ID = existingChart.ID;
            dto.DisplayName = existingChart.Name; 
            dto.Description = "Updated description only";

            var selectedFields = GetValidSelectedFields();

            // Act
            var result = await _mediator.Send(
                new UpdateChartConfigurationCommand(dto, selectedFields));

            // Assert
            Assert.True(result);
        }

        #endregion
    }
}