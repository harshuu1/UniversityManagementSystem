//using Application.Modules.RestPushIntegration.Queries;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetFieldsByTableIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public GetFieldsByTableIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetFieldsByTableId_ReturnsData_For_ValidTableId()
//        {
//            // Arrange
//            int tableId = 1; // must exist in test DB
//            var query = new GetFieldsByTableIdQuery(tableId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);

//            // Avoid IsType / IsAssignableFrom due to assembly identity issues
//            Assert.True(result is System.Collections.IEnumerable);           
//        }
//        [Fact]
//        public async Task GetFieldsByTableId_ReturnsEmptyList()
//        {
//            // Arrange
//            int tableId = 99999; // valid but no fields

//            var query = new GetFieldsByTableIdQuery(tableId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Empty(result);
//        }

//    }
//}