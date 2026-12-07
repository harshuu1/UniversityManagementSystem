//using Entities.Models.RestPullIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetAllRestPullIntegrationsHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetAllRestPullIntegrationsHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RestPullIntegrations_CanBeRetrieved()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var query = new GetAllRestPullIntegrationsQuery();

//            // Act
//            List<RestPullIntegrationHeaderModel> result = await mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.True(result.Count >= 0);
//        }

//        [Fact]
//        public async Task RestPullIntegrations_ReturnEmptyList()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetAllRestPullIntegrationsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }
//    }
//}