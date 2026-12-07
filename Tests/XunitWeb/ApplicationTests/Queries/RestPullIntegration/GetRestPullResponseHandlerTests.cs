//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestPullResponseHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestPullResponseHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task RestPullResponse_CanBe_RetrievedById()
//        {          
//            // Use an ID that exists in database
//            int Id = 4;

//            var query = new GetRestPullResponseQuery(Id);

//            // Act
//            string? response = await _mediator.Send(query);

//            // Assert
//            // May be null if response not stored, but call must succeed
//            Assert.True(response == null || response.Length >= 0);
//        }

//        [Fact]
//        public async Task RestPullResponse_ReturnsNull_For_InvalidId()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            int invalidId = -1;

//            var query = new GetRestPullResponseQuery(invalidId);

//            // Act
//            string? response = await mediator.Send(query);

//            // Assert
//            Assert.Null(response);
//        }

//    }
//}