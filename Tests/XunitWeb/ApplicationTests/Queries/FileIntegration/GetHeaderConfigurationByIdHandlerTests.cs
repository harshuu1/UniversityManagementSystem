//using Application.Modules.FileIntegration.Queries;
//using DTOs.FileIntegrations;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Xunit;
//using XunitWeb.TestInfrastructures;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetHeaderConfigurationByIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetHeaderConfigurationByIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnHeader_WhenExistsInDb()
//        {
//            var query = new GetHeaderConfigurationByIdQuery(21);

//            var result = await _mediator.Send(query);

//            Assert.NotNull(result);
//            Assert.Equal(21, result.ID);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnNull_WhenIdDoesNotExist()
//        {
//            var query = new GetHeaderConfigurationByIdQuery(1);

//            var result = await _mediator.Send(query);

//            Assert.Null(result);
//        }
//    }
//}
