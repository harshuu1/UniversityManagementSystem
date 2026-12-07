//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetTableIdFromHeaderHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetTableIdFromHeaderHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task GetTableIdFromHeader_ReturnsData_When_HeaderIdExists()
//        {
//            // Arrange
//            int headerId = 2005; // must exist in DB
//            var query = new GetTableIdFromHeaderQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.True(result!.Entity > 0);
//        }

//        [Fact]
//        public async Task GetTableIdFromHeader_ReturnsNull_When_HeaderIdDoesNotExist()
//        {
//            // Arrange
//            int headerId = 99999; // non-existing
//            var query = new GetTableIdFromHeaderQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.Null(result);
//        }

//    }
//}