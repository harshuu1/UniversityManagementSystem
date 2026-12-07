using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace XunitWeb.ApplicationTests.Queries.Kpi
{
    [Collection("Kpi")]
    public class GetAllKpisHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllKpisHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All KPIs

        [Fact]
        public async Task GetAllKpis_ShouldReturnList()
        {
            var query = new GetAllKpisQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Entities.Models.Kpi.KpiModel>>(result);
        }

        #endregion
    }
}