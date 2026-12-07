//using Application.Modules.FileIntegration.Handler;
//using Application.Modules.FileIntegration.Queries;
//using Entities.Enums;
//using Moq;
//using Services;
//using Xunit;
//using static Entities.Models.FileIntegration.FileIntegrationHeaderModel;

//namespace XunitWeb.ApplicationTests.Queries.FileIntegration
//{
//    public class GetFileColumnsHandlerTests
//    {
//        private readonly Mock<IFileColumnReaderService> _serviceMock;
//        private readonly GetFileColumnsHandler _handler;

//        public GetFileColumnsHandlerTests()
//        {
//            _serviceMock = new Mock<IFileColumnReaderService>();
//            _handler = new GetFileColumnsHandler(_serviceMock.Object);
//        }
//        [Fact]
//        public async Task Handle_ShouldReturnSuccess_WhenCsvFileIsValid()
//        {
//            // Arrange
//            var request = new FileColumnsRequest
//            {
//                FileName = "test.XML",
//                IntegrationName = IntegrationName.XMLIntegration
//            };

//            _serviceMock
//                .Setup(s => s.GetFileColumnsAsync(request))
//                .ReturnsAsync((true, new[] { "Col1", "Col2" }));

//            // Act
//            var result = await _handler.Handle(
//                new GetFileColumnsQuery(request),
//                CancellationToken.None);

//            // Assert
//            Assert.True(result.IsSuccess);
//        }
//        [Fact]
//        public async Task Handle_ShouldFail_WhenFileExtensionIsMissing()
//        {
//            var request = new FileColumnsRequest
//            {
//                FileName = "test",
//                IntegrationName = IntegrationName.XMLIntegration
//            };

//            var result = await _handler.Handle(
//                new GetFileColumnsQuery(request),
//                CancellationToken.None);

//            Assert.False(result.IsSuccess);
//            Assert.Equal("Invalid or missing file extension.", result.Result);
//        }
//        [Fact]
//        public async Task Handle_ShouldFail_WhenFileExtensionIsUnsupported()
//        {
//            var request = new FileColumnsRequest
//            {
//                FileName = "test.txt",
//                IntegrationName = IntegrationName.XMLIntegration
//            };

//            var result = await _handler.Handle(
//                new GetFileColumnsQuery(request),
//                CancellationToken.None);

//            Assert.False(result.IsSuccess);
//            Assert.Equal("Invalid or unsupported file type.", result.Result);
//        }
//    }
//}