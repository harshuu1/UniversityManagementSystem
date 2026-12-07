using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace XunitWeb.ApplicationTests.Queries.Kpi
{
    [Collection("Kpi")]
    public class GetKpiByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetKpiByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Record Exists

        [Fact]
        public async Task GetKpiById_RecordExists_ShouldReturnKpi()
        {
            using var connection = Services.GetRequiredService<IDbConnection>();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TOP 1 Id FROM admin.Kpi";

            var id = cmd.ExecuteScalar();

            Assert.NotNull(id);

            var query = new GetKpiByIdQuery(Convert.ToInt32(id));

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
        }

        #endregion


        #region 2 Id Does Not Exist

        [Fact]
        public async Task GetKpiById_IdDoesNotExist_ShouldReturnNull()
        {
            var query = new GetKpiByIdQuery(999999);

            var result = await _mediator.Send(query);

            Assert.Null(result);
        }

        #endregion
    }
}