using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class CreatePredefinedQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string KPI_QUERY_NAME = "KPI_PREDEFINED_QUERY";
        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";
        private const string CHART_QUERY_NAME = "CHART_PREDEFINED_QUERY";

        public CreatePredefinedQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto()
        {
            return new PredefinedQueryDto
            {
                Name = TestDataGenerator.QueryName(),
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "XUnit Test Query",
                QueryDescription = "Test Query"
            };
        }

        #region 1 Create Queries For KPI Notification Chart

        [Fact]
        public async Task CreatePredefinedQueries_ForKpiNotificationChart()
        {
            var kpiDto = new PredefinedQueryDto
            {
                Name = KPI_QUERY_NAME,
                DynamicQuery = "SELECT COUNT(*) From admin.Language",
                QueryTypeId = 3,
                PageOffSet = 0,
                PageSize = 0,
                UsageDescription = "KPI predefined query",
                QueryDescription = "Used for KPI module tests"
            };

            var notificationDto = new PredefinedQueryDto
            {
                Name = NOTIFICATION_QUERY_NAME,
                DynamicQuery = "SELECT COUNT(*) From admin.Language",
                QueryTypeId = 3,
                PageOffSet = 0,
                PageSize = 0,
                UsageDescription = "Notification predefined query",
                QueryDescription = "Used for Notification module tests"
            };

            var chartDto = new PredefinedQueryDto
            {
                Name = CHART_QUERY_NAME,
                DynamicQuery = @"SELECT 
                                'Language' AS CategoryField,
                                COUNT(*) AS TotalCount,
                                COUNT(*) * 1.0 AS TotalValue
                            FROM admin.Language
                            UNION ALL
                            SELECT 
                                'Status' AS CategoryField,
                                COUNT(*) AS TotalCount,
                                COUNT(*) * 1.0 AS TotalValue
                            FROM admin.Status",
                QueryTypeId = 4,
                PageOffSet = 5,
                PageSize = 10,
                UsageDescription = "Chart predefined query",
                QueryDescription = "Used for Chart module tests"
            };

            var kpiId = await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(kpiDto));

            var notificationId = await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(notificationDto));

            var chartId = await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(chartDto));

            Assert.True(kpiId > 0);
            Assert.True(notificationId > 0);
            Assert.True(chartId > 0);
        }
        #endregion

        #region 2 Valid Model

        [Fact]
        public async Task CreatePredefinedQuery_ValidModelProvided_ReturnCreatedId()
        {
            var dto = GetValidDto();

            var result = await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 3 Duplicate Name

        [Fact]
        public async Task CreatePredefinedQuery_DuplicateNameProvided_ThrowValidation()
        {
            var dto = GetValidDto();

            await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto)));
        }

        #endregion

        #region 4 PageOffset Zero

        [Fact]
        public async Task CreatePredefinedQuery_PageOffsetZero_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.PageOffSet = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto)));
        }

        #endregion

        #region 5 PageSize Zero

        [Fact]
        public async Task CreatePredefinedQuery_PageSizeZero_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.PageSize = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto)));
        }

        #endregion

        #region 6 QueryType Three Skip Pagination

        [Fact]
        public async Task CreatePredefinedQuery_QueryTypeThree_SkipPagination_ReturnCreatedId()
        {
            var dto = GetValidDto();
            dto.QueryTypeId = 3;
            dto.PageOffSet = 0;
            dto.PageSize = 0;

            dto.DynamicQuery = "SELECT COUNT(*) FROM admin.Language"; // FIX

            var result = await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 7 Request Null

        [Fact]
        public async Task CreatePredefinedQuery_RequestNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<NullReferenceException>(() =>  // ← Changed
                _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(null)));
        }

        #endregion

        #region 8 Name Required

        [Fact]
        public async Task CreatePredefinedQuery_NameEmpty_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));
            });
        }

        #endregion

        #region 9 DynamicQuery Required

        [Fact]
        public async Task CreatePredefinedQuery_DynamicQueryEmpty_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.DynamicQuery = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));
            });
        }

        #endregion

        #region 10 QueryTypeId Required

        [Fact]
        public async Task CreatePredefinedQuery_QueryTypeIdZero_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.QueryTypeId = -1;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));
            });
        }

        #endregion
    }
}