//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestPullIntegrationFrameworkDetailsHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestPullIntegrationFrameworkDetailsHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetDetailConfiguration_ReturnsResponse()
//        {
//            // Arrange
//            int headerId = 1; // must exist in test DB

//            var request = new Request
//            {
//                Skip = 0,
//                Take = 5
//            };

//            var query = new GetDetailConfigurationQuery(request, headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);
//            Assert.True(result.Total >= 0);
//        }

//        [Fact]
//        public async Task GetDetailConfiguration_ThrowsException_When_HeaderIdIsInvalid()
//        {
//            // Arrange
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 5
//            };

//            var query = new GetDetailConfigurationQuery(request, 0);

//            // Act & Assert
//            await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query)
//            );
//        }

//        [Fact]
//        public async Task GetDetailConfiguration_When_RequestIsNull()
//        {
//            // Arrange
//            int headerId = 2005;

//            var query = new GetDetailConfigurationQuery(null!, headerId);

//            // Act & Assert
//            await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query)
//            );
//        }
//    }
//}
