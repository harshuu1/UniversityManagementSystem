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
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace XunitWeb.ApplicationTests.Queries.PdfReportConfiguration
{
    [Collection("PdfReportConfiguration")]
    public class GetPdfReportConfigurationByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPdfReportConfigurationByIdHandlerTests()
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

        private async Task<int> CreateReport()
        {
            var dto = new PRCDto
            {
                Name = TestDataGenerator.PdfReportConfigurationName(),
                QueryId = 1,
                DetailQueryId = 2,
                UploadReport = CreateMockPdfFile().Object
            };

            return await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));
        }

        #region 1 Valid Get By Id

        [Fact]
        public async Task GetPdfReportConfigurationById_ValidId_ShouldReturnRecord()
        {
            // Arrange
            var id = await CreateReport();

            // Act
            var result = await _mediator.Send(new GetPdfReportConfigurationByIdQuery(id));

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result!.Id);
        }

        #endregion

        #region 2 Not Found

        [Fact]
        public async Task GetPdfReportConfigurationById_NonExistentId_ShouldReturnNull()
        {
            // Act
            var result = await _mediator.Send(new GetPdfReportConfigurationByIdQuery(int.MaxValue));

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPdfReportConfigurationById_IdZero_ShouldReturnNull()
        {
            // Act
            var result = await _mediator.Send(new GetPdfReportConfigurationByIdQuery(0));

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPdfReportConfigurationById_NegativeId_ShouldReturnNull()
        {
            // Act
            var result = await _mediator.Send(new GetPdfReportConfigurationByIdQuery(-1));

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}