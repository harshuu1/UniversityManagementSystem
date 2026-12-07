//using Application.Modules.EmailTemplate.Commands;
//using DTOs.EmailTemplate;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.EmailTemplate
//{
//    public class UpdateEmailTemplateHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task Handle_ShouldUpdateTestDbRecord()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new EmailTemplateDTO
//            {
//                ID = 1, // if this record does not exist, handler returns FALSE
//                Name = "Updated Handler111",
//                Description = "Updated Desc",
//                //Subject = "Updated Sub",
//               // Recipients = "updated@test.com",
//                Body = "Updated body"
//            };

//            var command = new EmailTemplateCommands.UpdateTemplateCommand(model);

//            var result = await mediator.Send(command);

//            Assert.IsType<bool>(result);
//        }
//    }
//}
