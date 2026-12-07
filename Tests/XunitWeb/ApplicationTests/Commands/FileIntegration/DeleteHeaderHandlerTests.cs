//using Application.Modules.FileIntegration.Commands;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.FileIntegration
//{
//    public class DeleteHeaderCommandTests : BaseTest
//    {
//        [Fact]
//        public async Task Handle_ShouldDeleteHeader_AndReturnTrue()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            // Create header
//            var headerId = await mediator.Send(
//                new CreateHeaderCommand(new CreateHeaderDTO
//                {
//                    Name = "XUNIT_DELETE_HEADER_SAFE",
//                    DirectionType = 1
//                }));

//            // Create detail
//            await mediator.Send(
//                new CreateDetailConfigurationCommand(new CreateDetailDTO
//                {
//                    HeaderConfigurationID = headerId,
//                    FileFieldName = "Field1"
//                }));

//            // Delete all details first
//            await mediator.Send(
//                new DeleteDetailConfigurationsByHeaderIdCommand(headerId));

//            // Now delete header
//            var result = await mediator.Send(
//                new DeleteHeaderCommand(headerId));

//            Assert.True(result);
//        }
//    }
//}
