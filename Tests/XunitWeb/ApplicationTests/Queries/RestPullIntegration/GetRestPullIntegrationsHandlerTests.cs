//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;
//using Entities.Models.Request;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestPullIntegrationsHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestPullIntegrationsHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RestPullIntegrations_CanBeRetrieved()
//        {
//            var request = new Request
//            {
//                Skip = 0,
//                Take = 10
//            };

//            var query = new GetRestPullIntegrationsQuery(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.NotNull(result.Data);

//            // At least one seeded row should exist
//            Assert.True(result.Data.Count > 0);
//        }

//        [Fact]
//        public async Task RestPullIntegrations_ShouldReturnEmpty_WhenFilterMatchesNothing()
//        {
//            var request = new Request
//            {
//                Skip = int.MaxValue, // forces empty result
//                Take = 10
//            };

//            var query = new GetRestPullIntegrationsQuery(request);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Empty(result.Data);
//        }
//    }
//}