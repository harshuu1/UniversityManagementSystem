//using Application.Modules.EmailTemplate.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.EmailTemplate
//{
//    public class GetEmailTemplateDropdownHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetEmailTemplateDropdownHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnDropdownData_WhenDbHasRecords()
//        {
//            var query = new EmailTemplateQueries.GetAllTemplateQuery();

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.True(result.Any());   // Expected to have at least 1 row from seed
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnNonNull_WhenDbIsEmptyOrHasData()
//        {
//            var query = new EmailTemplateQueries.GetAllTemplateQuery();

//            var result = await _mediator.Send(query);

//            // Cannot assert empty because DB has seeded EmailTemplate entries
//            Assert.NotNull(result);
//        }
//    }
//}
