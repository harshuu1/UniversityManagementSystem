//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;
//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestPullIntegrationByIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestPullIntegrationByIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetIntegrationById_WhenIdExists()
//        {
//            // Arrange
//            int integrationId = 1; // must exist in test DB
//            var query = new GetRestPullIntegrationByIdQuery(integrationId);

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
//            var query = new GetRestPullIntegrationByIdQuery(integrationId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.Null(result);
//        }
//    }
//}