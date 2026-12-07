//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration
//{
//    public class CreateHeaderCommandTests : BaseTest
//    {
//        [Fact]
//        public async Task Handle_ShouldInsertHeader_AndReturnId()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var dto = new CreateHeaderDTO
//            {
//                Name = "XUnit Filesdddsass Header",
//                Description = "Header created via xUnit",
//                DirectionType = 1
//            };

//            var command = new CreateHeaderCommand(dto);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//    }
//}
