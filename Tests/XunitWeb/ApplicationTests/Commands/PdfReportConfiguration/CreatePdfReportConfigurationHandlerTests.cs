using Application.Modules.PdfReportConfiguration.Commands;
using DTOs.PdfReportConfiguration;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace XunitWeb.ApplicationTests.Commands.PdfReportConfiguration
{
    [Collection("PdfReportConfiguration")]
    public class CreatePdfReportConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreatePdfReportConfigurationHandlerTests()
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

        private PRCDto GetValidDto()
        {
            return new PRCDto
            {
                Name = TestDataGenerator.PdfReportConfigurationName(),
                UploadReport = CreateMockPdfFile().Object,
                MaxDetailRecordsFirstPage = 10,
                ContinuationPageDetailCount = 15
            };
        }

        #region 1 Valid PDF Report Configuration

        [Fact]
        public async Task CreatePdfReportConfiguration_ValidData_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            dto.Name = TestDataGenerator.PdfReportConfigurationName();

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_ValidDataWithContinuationReport_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            dto.UploadContinuationReport = CreateMockPdfFile("continuation.pdf").Object;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 2 Name Validation

        [Fact]
        public async Task CreatePdfReportConfiguration_NullName_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            dto.Name = null!;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_EmptyName_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            dto.Name = string.Empty;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_WhitespaceName_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            dto.Name = "   ";

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        #endregion

        #region 3 Upload Report Validation

        [Fact]
        public async Task CreatePdfReportConfiguration_NullUploadReport_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            dto.UploadReport = null;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_EmptyUploadReport_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            var emptyFile = CreateMockPdfFile();
            emptyFile.Setup(f => f.Length).Returns(0);
            dto.UploadReport = emptyFile.Object;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_InvalidFileExtension_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            dto.UploadReport = CreateMockPdfFile("report.txt").Object;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(dto)));
        }

        #endregion

        #region 4 Duplicate Name Validation

        [Fact]
        public async Task CreatePdfReportConfiguration_DuplicateName_ThrowValidation()
        {
            // Arrange
            var dto = GetValidDto();
            // Act - Create first record
            await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Re-create the file mock since the stream is consumed after first send
            var duplicateDto = GetValidDto();
            duplicateDto.Name = dto.Name; // same name

            // Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreatePdfReportConfigurationCommand(duplicateDto)));
        }

        #endregion

        #region 5 Null DTO Validation

        [Fact]
        public async Task CreatePdfReportConfiguration_NullDto_ThrowValidation()
        {
            // Arrange
            var command = new CreatePdfReportConfigurationCommand(null!);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 6 Optional Fields

        [Fact]
        public async Task CreatePdfReportConfiguration_WithoutContinuationReport_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            dto.UploadContinuationReport = null;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_WithoutMaxDetailRecords_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            dto.MaxDetailRecordsFirstPage = null;
            dto.ContinuationPageDetailCount = null;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        #endregion

        #region 7 File Upload Edge Cases

        [Fact]
        public async Task CreatePdfReportConfiguration_LargePdfFile_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            var largeContent = new string('A', 1024 * 1024); // 1MB
            dto.UploadReport = CreateMockPdfFile("large_report.pdf", largeContent).Object;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_SpecialCharactersInFileName_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDto();
            dto.UploadReport = CreateMockPdfFile("report_2024-01-15_v1.0.pdf").Object;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        [Fact]
        public async Task CreatePdfReportConfiguration_ContinuationReportEmptyLength_ShouldSucceedAndIgnoreContinuation()
        {
            // Arrange
            var dto = GetValidDto();
            var emptyContFile = CreateMockPdfFile("continuation.pdf");
            emptyContFile.Setup(f => f.Length).Returns(0);
            dto.UploadContinuationReport = emptyContFile.Object;

            // Act
            var result = await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result > 0);
        }

        #endregion
    }
}