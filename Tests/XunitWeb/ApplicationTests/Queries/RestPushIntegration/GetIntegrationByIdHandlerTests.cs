//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetIntegrationByIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetIntegrationByIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task GetIntegrationById_WhenIdExists()
//        {
//            // Arrange
//            int integrationId = 2002; // must exist in test DB
//            var query = new GetIntegrationByIdQuery(integrationId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(integrationId, result!.ID);
//        }

//        [Fact]
//        public async Task GetIntegrationById_ReturnsNull_When_IdDoesNotExist()
//        {
//            // Arrange
//            int integrationId = 99999; // non-existing
//            var query = new GetIntegrationByIdQuery(integrationId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.Null(result);
//        }

//    }
//}

    