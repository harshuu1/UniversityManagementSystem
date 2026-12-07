//using Application.Modules.FileIntegration.Queries;
//using Entities.Models.FileIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetAllDetailConfigurationsQueryTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetAllDetailConfigurationsQueryTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnDetailConfigurations()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetAllDetailConfigurationsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsAssignableFrom<IEnumerable<FileIntegrationDetailModel>>(result);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmptyList_WhenNoHeadersExist()
//        {
//            // Act
//            var result = await _mediator.Send(
//                new GetAllDetailConfigurationsQuery());

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }
//    }
//}
