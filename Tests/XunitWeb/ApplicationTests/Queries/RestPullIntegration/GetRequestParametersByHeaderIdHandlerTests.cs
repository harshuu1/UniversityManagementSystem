//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRequestParametersByHeaderIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRequestParametersByHeaderIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetRequestParametersByHeaderId_ReturnsData_For_ValidHeaderId()
//        {
//            // Arrange
//            int headerId = 1; // must exist in test DB with request parameters
//            var query = new GetRequestParametersByHeaderIdQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);

//            // Avoid IsType / IsAssignableFrom due to assembly identity issues
//            Assert.True(result is System.Collections.IEnumerable);
//        }

//        [Fact]
//        public async Task GetRequestParametersByHeaderId_ReturnsEmptyList()
//        {
//            // Arrange
//            int headerId = 3; // valid but no parameters
//            var query = new GetRequestParametersByHeaderIdQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }
//    }
//}