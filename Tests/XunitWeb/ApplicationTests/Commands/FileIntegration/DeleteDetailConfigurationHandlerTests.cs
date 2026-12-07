//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration
//{
//    public class DeleteDetailConfigurationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteDetailConfigurationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldDeleteDetail_Directly()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var result = await mediator.Send(
//                new DeleteDetailConfigurationCommand(3));

//            Assert.IsType<bool>(result);
//        }

//    }
//}
