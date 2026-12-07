//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration
//{
//    public class UpdateHeaderCommandTests : BaseTest
//    {
//        [Fact]
//        public async Task Handle_ShouldUpdateHeader_AndReturnId()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            var dto = new UpdateHeaderDTO
//            {
//                ID = 21, // existing header ID
//                Name = "Updated Header Name",
//                Description = "Updated via xUnit",
//                TaskEnabled = true
//            };

//            var command = new UpdateHeaderCommand(dto);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }


//        [Fact]
//        public async Task UpdateHeader_ShouldFail_WhenHeaderNotFound()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var dto = new UpdateHeaderDTO
//            {
//                ID = 99,
//                Name = "Invalid"
//            };

//            await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(new UpdateHeaderCommand(dto)));
//        }

//    }
//}
