//using Application.Modules.TelerikReport.Handler;
//using Interfaces;
//using Moq;
//using static Application.Modules.TelerikReport.Commands.TelerikReportCommands;

//namespace XunitWeb.ApplicationTests.Commands.TelerikReport
//{
//    public class DownloadReportPdfHandlerTests
//    {
//        private readonly Mock<ITelerikReport> _mockRepo;
//        private readonly DownloadReportPdfHandler _handler;

//        public DownloadReportPdfHandlerTests()
//        {
//            _mockRepo = new Mock<ITelerikReport>();
//            _handler = new DownloadReportPdfHandler(_mockRepo.Object);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnPdfBytes()
//        {
//            // Arrange
//            var reportName = "TestReport";
//            var expectedBytes = new byte[] { 1, 2, 3, 4, 5 };
//            var command = new DownloadReportPdfCommand(reportName);

//            _mockRepo
//                .Setup(r => r.DownloadReportPdf(reportName, null))
//                .ReturnsAsync(expectedBytes);

//            // Act
//            var result = await _handler.Handle(command, CancellationToken.None);

//            // Assert
//            Assert.Equal(expectedBytes, result);
//            _mockRepo.Verify(r => r.DownloadReportPdf(reportName, null), Times.Once);
//        }

//        [Fact]
//        public async Task Handle_WithId_ShouldReturnPdfBytes()
//        {
//            // Arrange
//            var reportName = "TestReport";
//            var id = 123;
//            var expectedBytes = new byte[] { 1, 2, 3, 4, 5 };
//            var command = new DownloadReportPdfCommand(reportName, id);

//            _mockRepo
//                .Setup(r => r.DownloadReportPdf(reportName, id))
//                .ReturnsAsync(expectedBytes);

//            // Act
//            var result = await _handler.Handle(command, CancellationToken.None);

//            // Assert
//            Assert.Equal(expectedBytes, result);
//            _mockRepo.Verify(r => r.DownloadReportPdf(reportName, id), Times.Once);
//        }

//        [Fact]
//        public async Task Handle_ShouldReturnEmptyBytes_WhenReportNotFound()
//        {
//            // Arrange
//            var reportName = "NonExistentReport";
//            var expectedBytes = Array.Empty<byte>();
//            var command = new DownloadReportPdfCommand(reportName);

//            _mockRepo
//                .Setup(r => r.DownloadReportPdf(reportName, null))
//                .ReturnsAsync(expectedBytes);

//            // Act
//            var result = await _handler.Handle(command, CancellationToken.None);

//            // Assert
//            Assert.Equal(expectedBytes, result);
//            _mockRepo.Verify(r => r.DownloadReportPdf(reportName, null), Times.Once);
//        }
//    }
//}