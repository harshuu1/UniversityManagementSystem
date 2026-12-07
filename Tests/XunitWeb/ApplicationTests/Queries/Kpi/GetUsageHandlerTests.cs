using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace XunitWeb.ApplicationTests.Queries.Kpi
{
    [Collection("Kpi")]
    public class GetKpiUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetKpiUsageHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get KPI Usage

        [Fact]
        public async Task GetKpiUsage_ShouldReturnUsageObject()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Kpi";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var query = new GetKpiUsageQuery(Convert.ToInt32(id));

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
        }

        #endregion
    }
}