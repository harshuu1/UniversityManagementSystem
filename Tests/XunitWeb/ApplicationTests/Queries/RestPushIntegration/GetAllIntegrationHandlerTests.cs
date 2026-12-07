//using Entities.Models.Request;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetAllIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetAllIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RestPushIntegrations_CanBeRetrieved()
//        {
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new GetIntegrations(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);

//            // At least one seeded row should exist
//            Assert.True(result.Data.Count > 0);
//        }

//        [Fact]
//        public async Task RestPushIntegrations_ReturnEmpty_WhenFilterMatchesNothing()
//        {
//            var request = new Request
//            {
//                Skip = int.MaxValue, // forces empty result
//                Take = 10
//            };

//            var query = new GetIntegrations(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Empty(result.Data);
//        }
//    }
//}

