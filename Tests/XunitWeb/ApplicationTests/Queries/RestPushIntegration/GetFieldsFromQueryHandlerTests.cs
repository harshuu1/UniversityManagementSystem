//using Microsoft.AspNetCore.Mvc;
//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetFieldsFromQueryHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetFieldsFromQueryHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetFieldsFromQuery_Returns_OkResult_WithFields()
//        {
//            // Arrange
//            int queryId = 1; // must exist and have a valid SELECT query
//            var query = new GetFieldsFromQuery(queryId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var okResult = Assert.IsType<OkObjectResult>(result);

//            Assert.NotNull(okResult.Value);

//            // The handler returns an anonymous object list
//            var fields = okResult.Value as IEnumerable<object>;
//            Assert.NotNull(fields);
//            Assert.NotEmpty(fields);
//        }
//        [Fact]
//        public async Task GetFieldsFromQuery_ReturnBadRequest_When_QueryNotFound()
//        {
//            // Arrange
//            int queryId = 99999; // does not exist
//            var query = new GetFieldsFromQuery(queryId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var badRequest = Assert.IsType<BadRequestObjectResult>(result);

//            Assert.NotNull(badRequest.Value);
//        }

//        [Fact]
//        public async Task GetFieldsFromQuery_ReturnBadRequest_When_NoFieldsFound()
//        {
//            // Arrange
//            int queryId = 2001; // query exists but returns no schema columns
//            var query = new GetFieldsFromQuery(queryId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.IsType<BadRequestObjectResult>(result);
//        }

//    }
//}
