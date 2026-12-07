using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace XunitWeb.ApplicationTests.Queries.Kpi
{
    [Collection("Kpi")]
    public class GetKpisHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetKpisHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Normal Paging

        [Fact]
        public async Task GetKpis_ShouldReturnPagedResponse()
        {
            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var query = new GetKpisQuery(request);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        #endregion


        #region 2 Large Skip

        [Fact]
        public async Task GetKpis_LargeSkip_ShouldReturnEmptyOrValidResponse()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var query = new GetKpisQuery(request);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
        }

        #endregion
    }
}