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
    public class UpdatePdfReportConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdatePdfReportConfigurationHandlerTests()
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

        /// <summary>
        /// Creates a fresh PdfReportConfiguration and returns its generated ID.
        /// Each test that needs an existing record calls this to get a real ID.
        /// </summary>
        private async Task<int> CreateAndGetId(string? name = null)
        {
            var dto = new PRCDto
            {
                Name = name ?? TestDataGenerator.PdfReportConfigurationName(),
                UploadReport = CreateMockPdfFile().Object
            };

            return await _mediator.Send(new CreatePdfReportConfigurationCommand(dto));
        }

        private PRCDto GetValidUpdateDto(int id)
        {
            return new PRCDto
            {
                Id = id,
                Name = TestDataGenerator.PdfReportConfigurationName()
                // No UploadReport — update keeps existing file by default
            };
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdatePdfReportConfiguration_ValidData_ShouldSucceed()
        {
            // Arrange
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_WithNewMainReport_ShouldSucceed()
        {
            // Arrange — new file replaces the old one
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadReport = CreateMockPdfFile("updated_report.pdf", "new pdf content").Object;

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_WithNewContinuationReport_ShouldSucceed()
        {
            // Arrange — add a continuation report that didn't exist before
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadContinuationReport = CreateMockPdfFile("continuation.pdf").Object;

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_ClearContinuationReport_ShouldSucceed()
        {
            // Arrange — ContinuationReportFilePath is null/empty → handler sets it to null (clears it)
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadContinuationReport = null;
            dto.ContinuationReportFilePath = null; // triggers the "clear" branch

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_KeepExistingContinuationReport_ShouldSucceed()
        {
            // Arrange — no new file, but ContinuationReportFilePath has a value → handler keeps existing path
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadContinuationReport = null;
            dto.ContinuationReportFilePath = "existing_continuation.pdf"; // triggers the "keep" branch

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 DTO / ID Validation

        [Fact]
        public async Task UpdatePdfReportConfiguration_NullDto_ThrowValidation()
        {
            // Arrange
            var command = new UpdatePdfReportConfigurationCommand(null!);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_IdZero_ThrowValidation()
        {
            // Arrange
            var dto = GetValidUpdateDto(0);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_NegativeId_ThrowValidation()
        {
            // Arrange
            var dto = GetValidUpdateDto(-5);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        #endregion

        #region 3 Not Found

        [Fact]
        public async Task UpdatePdfReportConfiguration_NonExistentId_ThrowKeyNotFound()
        {
            // Arrange — use an ID that will never exist
            var dto = GetValidUpdateDto(int.MaxValue);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        #endregion

        #region 4 Duplicate Name Validation

        [Fact]
        public async Task UpdatePdfReportConfiguration_DuplicateName_ThrowValidation()
        {
            // Arrange — create two records, then try to rename the second to the first's name
            var takenName = TestDataGenerator.PdfReportConfigurationName();
            await CreateAndGetId(takenName);           // first record occupies the name
            var secondId = await CreateAndGetId();     // second record with a unique name

            var dto = GetValidUpdateDto(secondId);
            dto.Name = takenName;                      // attempt to steal the taken name

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_SameNameSameId_ShouldSucceed()
        {
            // Arrange — updating a record with its own existing name should NOT be treated as a duplicate
            var name = TestDataGenerator.PdfReportConfigurationName();
            var id = await CreateAndGetId(name);

            var dto = GetValidUpdateDto(id);
            dto.Name = name; // same name, same ID — ExistsByName excludes current ID

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 5 File Upload Validation

        [Fact]
        public async Task UpdatePdfReportConfiguration_InvalidMainReportExtension_ThrowValidation()
        {
            // Arrange
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadReport = CreateMockPdfFile("report.txt").Object;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_InvalidContinuationReportExtension_ThrowValidation()
        {
            // Arrange
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            dto.UploadContinuationReport = CreateMockPdfFile("continuation.docx").Object;

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdatePdfReportConfigurationCommand(dto)));
        }

        [Fact]
        public async Task UpdatePdfReportConfiguration_EmptyMainReportFile_KeepsExistingPath_ShouldSucceed()
        {
            // Arrange — empty file (Length = 0) triggers the "keep existing" branch, not an error
            var id = await CreateAndGetId();
            var dto = GetValidUpdateDto(id);
            var emptyFile = CreateMockPdfFile();
            emptyFile.Setup(f => f.Length).Returns(0);
            dto.UploadReport = emptyFile.Object;

            // Act
            var result = await _mediator.Send(new UpdatePdfReportConfigurationCommand(dto));

            // Assert
            Assert.True(result);
        }

        #endregion
    }
}