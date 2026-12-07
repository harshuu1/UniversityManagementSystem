using Application.Modules.PdfReportConfiguration.Commands;
using DTOs.PdfReportConfiguration;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Text;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace XunitWeb.ApplicationTests.Commands.PdfReportConfiguration
{
    [Collection("PdfReportConfiguration")]
    public class DeletePdfReportConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeletePdfReportConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private Mock<IFormFile> CreateMockPdfFile(string fileName = "report.pdf", string content = "fake pdf content")
        {
            var fileBytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(fileBytes);
            var file = new Mock<IFormFile>();

            file.Setup(f => f.FileName).Returns(fileName);
            file.Setup(f => f.Length).Returns(fileBytes.Length);
            file.Setup(f => f.OpenReadStream()).Returns(stream);
            file.Setup(f => f.ContentType).Returns("application/pdf");
            file.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), default))
                .Returns((Stream target, CancellationToken token) =>
                {
                    stream.Position = 0;
                    return stream.CopyToAsync(target, token);
                });

            return file;
        }

        private async Task<int> CreateReport(bool withContinuation = false)
        {
            var dto = new PRCDto
            {
                Name = TestDataGenerator.PdfReportConfigurationName(),
                QueryId = 1,
                DetailQueryId = 2,
                UploadReport = CreateMockPdfFile().Object,
                UploadContinuationReport = withContinuation
                    ? CreateMockPdfFile("continuation.pdf").Object
                    : null
            };

            return await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeletePdfReportConfiguration_ValidId_ShouldReturnTrue()
        {
            // Arrange
            var id = await CreateReport();

            // Act
            var result = await _mediator.Send(new DeletePdfReportConfigurationCommand(id));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeletePdfReportConfiguration_WithContinuationReport_ShouldReturnTrue()
        {
            // Arrange — report that has both main + continuation file paths set
            var id = await CreateReport(withContinuation: true);

            // Act
            var result = await _mediator.Send(new DeletePdfReportConfigurationCommand(id));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Not Found

        [Fact]
        public async Task DeletePdfReportConfiguration_NonExistentId_ThrowKeyNotFound()
        {
            // Arrange
            var command = new DeletePdfReportConfigurationCommand(int.MaxValue);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(command));
        }

        [Fact]
        public async Task DeletePdfReportConfiguration_IdZero_ThrowKeyNotFound()
        {
            // Arrange
            var command = new DeletePdfReportConfigurationCommand(0);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(command));
        }

        [Fact]
        public async Task DeletePdfReportConfiguration_NegativeId_ThrowKeyNotFound()
        {
            // Arrange
            var command = new DeletePdfReportConfigurationCommand(-1);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 3 Delete Already Deleted

        [Fact]
        public async Task DeletePdfReportConfiguration_AlreadyDeleted_ThrowKeyNotFound()
        {
            // Arrange
            var id = await CreateReport();
            await _mediator.Send(new DeletePdfReportConfigurationCommand(id));

            // Act & Assert — second delete on same id should not find the record
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(new DeletePdfReportConfigurationCommand(id)));
        }

        #endregion
    }
}