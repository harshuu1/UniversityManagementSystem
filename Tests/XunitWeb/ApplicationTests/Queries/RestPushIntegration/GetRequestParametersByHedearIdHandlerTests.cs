//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetRequestParametersByHedearIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRequestParametersByHedearIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task GetRequestParametersByHeaderId_ReturnsData_For_ValidHeaderId()
//        {
//            // Arrange
//            int headerId = 1004; // must exist in test DB with request parameters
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
//            int headerId = 2005; // valid but no parameters
//            var query = new GetRequestParametersByHeaderIdQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }

//    }
//}
