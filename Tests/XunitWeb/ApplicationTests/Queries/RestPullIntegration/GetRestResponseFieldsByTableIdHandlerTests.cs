//using DTOs.RestPullIntegration;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.ApplicationTests.Common;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class GetRestResponseFieldsByTableIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetRestResponseFieldsByTableIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RestResponseFields_CanBe_RetrievedByTableId()
//        {
//            int tableId = 1;

//            var query = new GetRestResponseFieldsByTableIdQuery(tableId);

//            // Act
//            IEnumerable<RestResponseFieldDto> result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//        }

//        [Fact]
//        public async Task RestResponseFields_ReturnsEmpty()
//        {
//            // Arrange
//            var mediator = Services.GetRequiredService<IMediator>();

//            // TableId that has no RestPullResponse
//            int tableId = 9999;

//            var query = new GetRestResponseFieldsByTableIdQuery(tableId);

//            // Act
//            var result = await mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }

//    }
//}
