using Application.Modules.Kpi.Commands;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Kpi;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Commands.KpiCommands;

namespace XunitWeb.ApplicationTests.Commands.Kpi
{
    [Collection("Kpi")]
    public class CreateKpiHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string KPI_QUERY_NAME = "KPI_PREDEFINED_QUERY";

        public CreateKpiHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetKpiPredefinedQueryId()
        {
            var queries = await _mediator.Send(
                new PredefinedQueryQueries.GetAllPredefinedQueries(null));

            var query = queries.First(q => q.Name == KPI_QUERY_NAME);

            return query.ID;
        }

        private KpiDto GetValidDto(int queryId)
        {
            return new KpiDto
            {
                KPITitle = "Sales KPI",
                DisplayName = TestDataGenerator.KpiName(),
                GoalValue = 100,
                Threshold = 10,
                PredefinedQueryId = queryId
            };
        }

        #region 1 Valid KPI

        [Fact]
        public async Task CreateKpi_ValidData_ShouldSucceed()
        {
            var queryId = await GetKpiPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.KPITitle = "Total Sales";
            dto.ActualValue = 50;

            var result = await _mediator.Send(new CreateKpiCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 GoalValue <= 0

        [Fact]
        public async Task CreateKpi_GoalValueZero_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.GoalValue = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateKpiCommand(dto)));
        }

        #endregion

        #region 3 Threshold <= 0

        [Fact]
        public async Task CreateKpi_ThresholdZero_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.Threshold = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateKpiCommand(dto)));
        }

        #endregion

        #region 4 Threshold >= GoalValue

        [Fact]
        public async Task CreateKpi_ThresholdGreaterOrEqualGoal_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.GoalValue = 100;
            dto.Threshold = 100;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateKpiCommand(dto)));
        }

        #endregion

        #region 5 PredefinedQueryId invalid

        [Fact]
        public async Task CreateKpi_InvalidPredefinedQueryId_ThrowValidation()
        {
            var dto = GetValidDto(0);

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateKpiCommand(dto));
            });
        }

        #endregion

        #region 6 Duplicate DisplayName

        [Fact]
        public async Task CreateKpi_DuplicateDisplayName_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();

            var dto = GetValidDto(queryId);

            await _mediator.Send(new CreateKpiCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateKpiCommand(dto)));
        }

        #endregion


    }
}