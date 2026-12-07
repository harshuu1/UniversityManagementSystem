//using Application.Modules.EmailTemplate.Commands;
//using Application.Modules.EmailTemplate.Handler;
//using AutoMapper;
//using DTOs.EmailTemplate;
//using Entities.Models.EmailTemplate;
//using Interfaces;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.EmailTemplate
//{
//    public class CreateEmailTemplateHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task Handle_ShouldInsertIntoTestDb()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new EmailTemplateDTO
//            {
//                Name = "XUnit Insert",
//                Description = "Test Desc",
//                //Subject = "Test Sub",
//                //Recipients = "xunit@test.com",
//                Body = "Testing"
//            };

//            var command = new EmailTemplateCommands.CreateTemplateCommand(model);

//            var result = await mediator.Send(command);

//            Assert.True(result > 0);
//        }
//    }

//}
