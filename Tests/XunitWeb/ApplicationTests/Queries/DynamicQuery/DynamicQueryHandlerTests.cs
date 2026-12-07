//using Application.Modules.DynamicQuery.Handler;
//using Application.Modules.DynamicQuery.Queries;
//using Entities.Models.DynamicQuery;
//using FluentAssertions;
//using Interfaces;
//using Moq;
//using AutoFixture;

//namespace XunitWeb.ApplicationTests.Queries.DynamicQuery
//{
//    public class DynamicQueryHandlerTests
//    {
//        private readonly Mock<IDynamicQuery> _dynamicQueryMock;
//        private readonly DynamicQueryHandler _handler;
//        private readonly Fixture _fixture;

//        public DynamicQueryHandlerTests()
//        {
//            _dynamicQueryMock = new Mock<IDynamicQuery>();
//            _handler = new DynamicQueryHandler(_dynamicQueryMock.Object);
//            _fixture = new Fixture();
//        }

//        [Fact]
//        public async Task Handle_Should_Return_Count_From_Repository()
//        {
//            // Arrange
//            var inputQuery = "SELECT COUNT(*) FROM Users";
//            var model = new DynamicQueryModel { Query = inputQuery };
//            var request = new DynamicQueryQueries(model);

//            // Auto-generated dynamic value (not static)
//            int repositoryResult = _fixture.Create<int>();

//            _dynamicQueryMock
//                .Setup(x => x.ExecuteQueryCountAsync(inputQuery))
//                .ReturnsAsync(repositoryResult);

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            result.Count.Should().Be(repositoryResult);
//        }

//        [Fact]
//        public async Task Handle_Should_Return_Error_When_Query_Is_Null()
//        {
//            // Arrange
//            var model = new DynamicQueryModel { Query = null };
//            var requestNull = new DynamicQueryQueries(model);

//            // Act
//            var resultNull = await _handler.Handle(requestNull, CancellationToken.None);

//            // Arrange second case (empty string)
//            model.Query = "";
//            var requestEmpty = new DynamicQueryQueries(model);

//            // Act
//            var resultEmpty = await _handler.Handle(requestEmpty, CancellationToken.None);

//            if (string.IsNullOrEmpty(requestNull.Request.Query) ||
//                string.IsNullOrEmpty(requestEmpty.Request.Query))
//            {
//                resultNull.Count.Should().Be(0);
//                resultNull.Error.Should().Be("query is invalid");
//            }

//            // Repository should never be called
//            _dynamicQueryMock.Verify(x => x.ExecuteQueryCountAsync(It.IsAny<string>()), Times.Never);
//        }

//    }
//}
