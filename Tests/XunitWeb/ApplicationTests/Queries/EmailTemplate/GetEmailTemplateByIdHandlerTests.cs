//using Application.Modules.EmailTemplate.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.EmailTemplate
//{
//    public class GetEmailTemplateByIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetEmailTemplateByIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnTemplate_WhenExistsInDb()
//        {
//            // ID must exist (based on your seed)
//            var query = new EmailTemplateQueries.GetTemplateByIdQuery(2);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Equal(2, result.ID);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnNull_WhenIdDoesNotExist()
//        {
//            var query = new EmailTemplateQueries.GetTemplateByIdQuery(999999);

//            var result = await _mediator.Send(query);

//            Assert.Null(result);
//        }
//    }
//}
