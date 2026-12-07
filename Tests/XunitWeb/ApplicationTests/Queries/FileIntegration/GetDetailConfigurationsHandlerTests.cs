//using Application.Modules.FileIntegration.Commands;
//using Application.Modules.FileIntegration.Queries;
//using DTOs.FileIntegrations;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetDetailConfigurationsQueryTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetDetailConfigurationsQueryTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnResultObject()
//        {
           
         
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10   
//            };

//            // Act
//            var result = await _mediator.Send(
//                new GetDetailConfigurationsQuery(request, 1));

//            // Assert
//            Assert.NotNull(result);
//        }
//    }
//}
