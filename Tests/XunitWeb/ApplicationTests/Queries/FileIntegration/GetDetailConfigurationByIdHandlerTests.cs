//using Application.Modules.FileIntegration.Commands;
//using Application.Modules.FileIntegration.Queries;
//using DTOs.FileIntegrations;
//using Entities.Models.FileIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetDetailConfigurationByIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetDetailConfigurationByIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnDetail_WhenDetailExists()
//        {
 

//            // Act
//            var result = await _mediator.Send(
//                new GetDetailConfigurationByIdQuery(34));

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<FileIntegrationDetailModel>(result);
//            Assert.Equal(34, result.ID);
//        }
//    }
//}
