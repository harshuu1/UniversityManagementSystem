using Application.Modules.Kpi.Commands;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Kpi;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Commands.KpiCommands;

namespace XunitWeb.ApplicationTests.Commands.Kpi
{
    [Collection("Kpi")]
    public class DeleteKpiHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string KPI_QUERY_NAME = "KPI_PREDEFINED_QUERY";

        public DeleteKpiHandlerTests()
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
                KPITitle = "KPI To Delete",
                DisplayName = $"DeleteKpi_{Guid.NewGuid()}",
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

        #region 1 Valid Delete

        [Fact]
        public async Task DeleteKpi_ValidIdProvided_ShouldReturnTrue()
        {
            // Arrange
            var queryId = await GetKpiPredefinedQueryId();
            var createdKpiId = await CreateKpi(queryId);

            var command = new DeleteKpiCommand(createdKpiId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 KPI Id Does Not Exist

        [Fact]
        public async Task DeleteKpi_IdDoesNotExist_ShouldReturnFalse()
        {
            var command = new DeleteKpiCommand(999999);

            var result = await _mediator.Send(command);

            Assert.False(result);
        }

        #endregion
    }
}