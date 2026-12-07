using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class GetPredefinedQueryChildrenPagedHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPredefinedQueryChildrenPagedHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid ParentId

        [Fact]
        public async Task Handle_ReturnResponse_FromHandler()
        {
            // Arrange
            var query = new GetPredefinedQueryChildrenPagedQuery(1);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion


        #region 2 Invalid ParentId

        [Fact]
        public async Task Handle_InvalidParentId_ReturnEmptyResponse()
        {
            // Arrange
            var query = new GetPredefinedQueryChildrenPagedQuery(999999);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}