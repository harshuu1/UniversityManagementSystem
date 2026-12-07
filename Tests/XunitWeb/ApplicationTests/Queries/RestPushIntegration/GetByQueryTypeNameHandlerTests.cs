//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetByQueryTypeNameHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetByQueryTypeNameHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetByQueryTypeName_Returns_PredefinedQueries()
//        {
//            // Arrange
//            var query = new GetByQueryTypeNameQuery();

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.True(result.Any());
//        }

//        [Fact]
//        public async Task GetByQueryTypeName_ReturnsResult_Without_Exception()
//        {
//            // Arrange
//            var query = new GetByQueryTypeNameQuery(); //If DB may return empty data

//            // Act
//            var exception = await Record.ExceptionAsync(() =>
//                _mediator.Send(query)
//            );

//            // Assert
//            Assert.Null(exception);
//        }

//    }
//}