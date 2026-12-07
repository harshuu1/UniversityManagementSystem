//using Application.Modules.EmailTemplate.Queries;
//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.EmailTemplate
//{
//    public class GetEmailTemplatesHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetEmailTemplatesHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnTemplates_FromRealDb()
//        {
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new EmailTemplateQueries.GetAllTemplateByFilterQuery(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);

//            // At least one seeded row should exist
//            Assert.True(result.Data.Count > 0);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmpty_WhenFilterMatchesNothing()
//        {
//            var request = new Request
//            {
//                Skip = int.MaxValue, // forces empty result
//                Take = 10
//            };

//            var query = new EmailTemplateQueries.GetAllTemplateByFilterQuery(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Empty(result.Data);
//        }
//    }
//}
