//using Application.Modules.FileIntegration.Queries;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetHeaderConfigurationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetHeaderConfigurationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnHeaders_FromRealDb()
//        {
//            // Arrange
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new GetHeaderConfigurationQuery(request);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);

//            // Same logic as EmailTemplate test
//            Assert.True(result.Data.Count > 0);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmpty_WhenFilterMatchesNothing()
//        {
//            // Arrange
//            var request = new Request
//            {
//                Skip = int.MaxValue, 
//                Take = 10
//            };

//            var query = new GetHeaderConfigurationQuery(request);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);
//            Assert.Empty(result.Data);
//        }
//    }
//}
