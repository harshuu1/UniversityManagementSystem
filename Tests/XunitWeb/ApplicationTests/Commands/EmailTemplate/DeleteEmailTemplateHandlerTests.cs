//using Application.Modules.EmailTemplate.Commands;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Commands.EmailTemplate
//{
//    public class DeleteEmailTemplateHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DeleteEmailTemplateHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldDeleteTestRecord()
//        {
//            var command = new EmailTemplateCommands.DeleteTemplateCommand(3);

//            var result = await _mediator.Send(command);

//            Assert.IsType<bool>(result);
//        }

//    }
//}
