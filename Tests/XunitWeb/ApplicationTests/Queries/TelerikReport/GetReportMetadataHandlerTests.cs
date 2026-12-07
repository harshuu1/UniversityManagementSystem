//using Application.Modules.TelerikReport.Handler;
//using DTOs;
//using Interfaces;
//using Moq;
//using static Application.Modules.TelerikReport.Queries.TelerikReportQueries;

//namespace XunitWeb.ApplicationTests.Queries.TelerikReport
//{
//    public class GetReportMetadataHandlerTests
//    {
//        private readonly Mock<ITelerikReport> _mockRepo;
//        private readonly GetReportMetadataHandler _handler;

//        public GetReportMetadataHandlerTests()
//        {
//            _mockRepo = new Mock<ITelerikReport>();
//            _handler = new GetReportMetadataHandler(_mockRepo.Object);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnMetadata_WhenReportExists()
//        {
//            // Arrange
//            var reportName = "TestReport";
//            var expectedMetadata = new ReportMetadata
//            {
//                FileName = "TestReport.trdp",
//                DisplayName = "Test Report",
//                FileSize = 1024,
//                LastModified = DateTime.UtcNow,
//                Extension = ".trdp",
//                SupportsParameters = true,
//                Parameters = new List<ReportParameter>
//                {
//                    new ReportParameter { Name = "Id", Type = "int", Value = null }
//                }
//            };

//            _mockRepo
//                .Setup(r => r.GetReportMetadata(reportName))
//                .ReturnsAsync(expectedMetadata);

//            var query = new GetReportMetadataQuery(reportName);

//            // Act
//            var result = await _handler.Handle(query, CancellationToken.None);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(expectedMetadata.FileName, result.FileName);
//            Assert.Equal(expectedMetadata.DisplayName, result.DisplayName);
//            Assert.Equal(expectedMetadata.FileSize, result.FileSize);
//            Assert.Equal(expectedMetadata.SupportsParameters, result.SupportsParameters);
//            Assert.Single(result.Parameters);
//            _mockRepo.Verify(r => r.GetReportMetadata(reportName), Times.Once);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnNull_WhenReportNotFound()
//        {
//            // Arrange
//            var reportName = "NonExistentReport";

//            _mockRepo.Setup(r => r.GetReportMetadata(reportName))
//                .ReturnsAsync((ReportMetadata?)null!);

//            var query = new GetReportMetadataQuery(reportName);

//            // Act
//            var result = await _handler.Handle(query, CancellationToken.None);

//            // Assert
//            Assert.Null(result);
//            _mockRepo.Verify(r => r.GetReportMetadata(reportName), Times.Once);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnMetadataWithoutParameters_WhenReportHasNoParameters()
//        {
//            // Arrange
//            var reportName = "SimpleReport";
//            var expectedMetadata = new ReportMetadata
//            {
//                FileName = "SimpleReport.trdp",
//                DisplayName = "Simple Report",
//                FileSize = 512,
//                LastModified = DateTime.UtcNow,
//                Extension = ".trdp",
//                SupportsParameters = false,
//                Parameters = new List<ReportParameter>()
//            };

//            _mockRepo
//                .Setup(r => r.GetReportMetadata(reportName))
//                .ReturnsAsync(expectedMetadata);

//            var query = new GetReportMetadataQuery(reportName);

//            // Act
//            var result = await _handler.Handle(query, CancellationToken.None);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(expectedMetadata.FileName, result.FileName);
//            Assert.False(result.SupportsParameters);
//            Assert.Empty(result.Parameters);
//            _mockRepo.Verify(r => r.GetReportMetadata(reportName), Times.Once);
//        }
//    }
//}