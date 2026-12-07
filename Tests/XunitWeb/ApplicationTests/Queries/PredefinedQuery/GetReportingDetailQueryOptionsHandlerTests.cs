using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class GetReportingDetailQueryOptionsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetReportingDetailQueryOptionsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid Query Id

        [Fact]
        public async Task Handle_ReturnReportingQueries_FromHandler()
        {
            // Arrange
            var request = new GetReportingDetailQueryQuery(1);

            // Act
            var result = await _mediator.Send(request);

            // Assert
            Assert.NotNull(result);
        }

        #endregion


        #region 2 Query Works With Different Id

        [Fact]
        public async Task Handle_Work_WhenCurrentDetailQueryIdIsDifferent()
        {
            // Arrange
            var request = new GetReportingDetailQueryQuery(999999);

            // Act
            var result = await _mediator.Send(request);

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}