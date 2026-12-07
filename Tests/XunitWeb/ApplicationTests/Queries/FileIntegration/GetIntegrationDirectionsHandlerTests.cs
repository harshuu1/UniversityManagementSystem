//using Application.Modules.FileIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetIntegrationDirectionsQueryTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetIntegrationDirectionsQueryTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnDirections()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetIntegrationDirectionsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotEmpty(result);
//        }
//    }
//}
