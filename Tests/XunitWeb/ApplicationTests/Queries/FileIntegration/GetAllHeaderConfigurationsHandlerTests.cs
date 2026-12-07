//using Application.Modules.FileIntegration.Queries;
//using Entities.Models.FileIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetAllHeaderConfigurationsQueryTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetAllHeaderConfigurationsQueryTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnAllHeaders()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetAllHeaderConfigurationsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsAssignableFrom<IEnumerable<FileIntegrationHeaderModel>>(result);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmptyList_WhenNoHeadersExist()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetAllHeaderConfigurationsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }
//    }
//}
