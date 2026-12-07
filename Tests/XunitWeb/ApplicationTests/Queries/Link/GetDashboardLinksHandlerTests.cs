using Application.Modules.Link.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Link
{
    [Collection("Link")]
    public class GetDashboardLinksHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetDashboardLinksHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Should Return List

        [Fact]
        public async Task GetDashboardLinks_ShouldReturnList()
        {
            var query = new LinkQueries.GetDashboardLinksQuery(1);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.True(result.Count >= 0);
        }

        #endregion


        #region 2 Dashboard Has No Links

        [Fact]
        public async Task GetDashboardLinks_DashboardHasNoLinks_ReturnEmptyList()
        {
            var query = new LinkQueries.GetDashboardLinksQuery(999999);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}