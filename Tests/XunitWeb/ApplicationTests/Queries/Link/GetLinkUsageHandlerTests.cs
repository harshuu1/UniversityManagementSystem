using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Link.Queries.LinkQueries;

namespace XunitWeb.ApplicationTests.Queries.Link
{
    [Collection("Link")]
    public class GetLinkUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetLinkUsageHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Usage Exists

        [Fact]
        public async Task GetLinkUsage_ShouldReturnList()
        {
            var query = new GetLinkUsageQuery(1);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<object>>(result);
        }

        #endregion


        #region 2 No Usage Exists

        [Fact]
        public async Task GetLinkUsage_NoUsageExists_ReturnEmptyList()
        {
            var query = new GetLinkUsageQuery(999999);

            var result = await _mediator.Send(query);

            var castResult = Assert.IsType<List<object>>(result);
            Assert.Empty(castResult);
        }

        #endregion
    }
}