//using Microsoft.Extensions.DependencyInjection;
//using MediatR;
//using Application.Modules.RestPullIntegration.Queries;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class IsIntegrationNameDuplicateHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public IsIntegrationNameDuplicateHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task ReturnsTrue_When_Name_AlreadyExists()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var query = new RestPullIntegrationQueries
//                .IsIntegrationNameDuplicateQuery("ValidIntegration", null);

//            // Act
//            var result = await mediator.Send(query);

//            // Assert
//            Assert.True(result);
//        }

//        [Fact]
//        public async Task ReturnsFalse_When_NameDoesNotExist()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var query = new RestPullIntegrationQueries
//                .IsIntegrationNameDuplicateQuery("RestPullIntegration", null);

//            // Act
//            var result = await mediator.Send(query);

//            // Assert
//            Assert.False(result);
//        }

//        [Fact]
//        public async Task ReturnsFalse_When_SameName_ButExcludedId()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var allIntegrations =
//                await mediator.Send(new GetAllRestPullIntegrationsQuery());

//            var integration = allIntegrations.First();

//            var query = new RestPullIntegrationQueries
//                .IsIntegrationNameDuplicateQuery(integration.Name, integration.ID);

//            // Act
//            var result = await mediator.Send(query);

//            // Assert
//            Assert.False(result);
//        }

//    }
//}