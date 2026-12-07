//using Application.Modules.FileIntegration.Commands;
//using Application.Modules.FileIntegration.Queries;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetDetailFileIntegrationUsageQueryTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetDetailFileIntegrationUsageQueryTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }
//        [Fact]
//        public async Task Handle_ShouldReturnAllRecords_WhenUsageCountIsLessThanOrEqualToThree()
//        {
          
//            // Act
//            var result = await _mediator.Send(
//                new GetDetailFileIntegrationUsageQuery(1));

//            // Assert
//            Assert.NotNull(result);
//            Assert.True(result.Count <= 3);
//            Assert.DoesNotContain(result, r =>
//                r.Values.Any(v => v?.ToString()?.Contains("more") == true));
//        }

//    }
//}
