//using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;
//using MediatR;
//using XunitWeb.ApplicationTests.Common;
//using Microsoft.Extensions.DependencyInjection;

//namespace XunitWeb.ApplicationTests.Queries.RestPushIntegration
//{
//    public class GetJsonKeysByHeaderIdHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;
//        public GetJsonKeysByHeaderIdHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task GetJsonKeysByHeaderId_Returns_Keys_When_JsonIsObject()
//        {
//            // Arrange
//            int headerId = 2002; 
//            var query = new GetJsonKeysByHeaderIdQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotEmpty(result);

//            // Optional strong assertion
//            Assert.All(result, key =>
//                Assert.False(string.IsNullOrWhiteSpace(key))
//            );
//        }

//        [Fact]
//        public async Task GetJsonKeysByHeaderId_Returns_DistinctKeys_WhenJsonIsArray()
//        {
//            // Arrange
//            int headerId = 2002; // must exist and contain JSON array
//            var query = new GetJsonKeysByHeaderIdQuery(headerId);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(result.Distinct().Count(), result.Count);
//        }

//        [Fact]
//        public async Task GetJsonKeysByHeaderId_ThrowsException_When_HeaderIdIsInvalid()
//        {
//            // Arrange
//            var query = new GetJsonKeysByHeaderIdQuery(0);

//            // Act & Assert
//            await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query)
//            );
//        }

//        [Fact]
//        public async Task GetJsonKeysByHeaderId_ThrowsException_When_JsonNotFound()
//        {
//            // Arrange
//            int headerId = 99999; // valid but no JSON stored
//            var query = new GetJsonKeysByHeaderIdQuery(headerId);

//            // Act & Assert
//            await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query)
//            );
//        }

//    }
//}