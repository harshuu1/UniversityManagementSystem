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
    public class UpdateKpiHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string KPI_QUERY_NAME = "KPI_PREDEFINED_QUERY";

        public UpdateKpiHandlerTests()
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

        private KpiDto GetValidKpi(int queryId)
        {
            return new KpiDto
            {
                KPITitle = "Initial KPI",
                DisplayName = TestDataGenerator.KpiName(),
                GoalValue = 100,
                ActualValue = 50,
                Threshold = 10,
                PredefinedQueryId = queryId
            };
        }

        private async Task<int> CreateKpi(int queryId)
        {
            var dto = GetValidKpi(queryId);
            return await _mediator.Send(new CreateKpiCommand(dto));
        }

        #region 1 GoalValue <= 0

        [Fact]
        public async Task UpdateKpi_GoalValueZero_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();
            var kpiId = await CreateKpi(queryId);

            var dto = GetValidKpi(queryId);
            dto.Id = kpiId;
            dto.GoalValue = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateKpiCommand(dto)));
        }

        #endregion

        #region 2 Threshold >= GoalValue

        [Fact]
        public async Task UpdateKpi_ThresholdGreaterThanGoal_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();
            var kpiId = await CreateKpi(queryId);

            var dto = GetValidKpi(queryId);
            dto.Id = kpiId;
            dto.Threshold = 150;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateKpiCommand(dto)));
        }

        #endregion

        #region 3 Threshold Equal Goal

        [Fact]
        public async Task UpdateKpi_ThresholdEqualGoal_ThrowValidation()
        {
            var queryId = await GetKpiPredefinedQueryId();
            var kpiId = await CreateKpi(queryId);

            var dto = GetValidKpi(queryId);
            dto.Id = kpiId;
            dto.Threshold = 100;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateKpiCommand(dto)));
        }

        #endregion

        #region 4 KPI Id does not exist

        [Fact]
        public async Task UpdateKpi_KpiIdDoesNotExist_ReturnFalse()
        {
            var queryId = await GetKpiPredefinedQueryId();
            var dto = GetValidKpi(queryId);
            dto.Id = 999999;

            var result = await _mediator.Send(new UpdateKpiCommand(dto));

            Assert.False(result);
        }

        #endregion

        #region 5 Valid Update

        [Fact]
        public async Task UpdateKpi_ValidData_ShouldSucceed()
        {
            var queryId = await GetKpiPredefinedQueryId();
            var kpiId = await CreateKpi(queryId);

            var dto = GetValidKpi(queryId);
            dto.Id = kpiId;
            dto.GoalValue = 200;
            dto.ActualValue = 150;
            dto.Threshold = 20;

            var result = await _mediator.Send(new UpdateKpiCommand(dto));

            Assert.True(result);
        }

        #endregion
    }
}