using System.ComponentModel.DataAnnotations;
using Application.Modules.Document.Commands;
using DTOs.Document;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Document
{
    [Collection("Document")]
    public class UpdateDocumentHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateDocumentHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DocumentDto GetValidUpdateDto(int id)
        {
            return new DocumentDto
            {
                ID = id,
                Name = $"Updated-{TestDataGenerator.RandomAlphabet()}",
                Description = "Updated"
            };
        }

        private DocumentDto GetValidCreateDto(string fileName, string? name = null)
        {
            return new DocumentDto
            {
                Name = name ?? $"Document-{TestDataGenerator.RandomAlphabet()}",
                Description = "Initial document",
                File = CreateFakeFile(fileName, new byte[] { 1, 2, 3, 4 })
            };
        }

        private async Task<(int Id, string FileName)> CreateTestDocument(string? name = null, string? fileName = null)
        {
            var actualFileName = fileName ?? $"{TestDataGenerator.RandomAlphabet(12)}.pdf";
            var dto = GetValidCreateDto(actualFileName, name);

            var id = await _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto));
            return (id, actualFileName);
        }

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }
        #region 1 Without New File
        [Fact]
        public async Task UpdateDocument_WithoutNewFile_UpdateDocument()
        {
            var (documentId, existingFileName) = await CreateTestDocument();
            var existingFilePath = Path.Combine(BasePath, "Documents", existingFileName);

            Assert.True(File.Exists(existingFilePath));

            var dto = GetValidUpdateDto(documentId);
            dto.Description = "Updated without changing file";

            var result = await _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto));

            Assert.True(result);
            Assert.True(File.Exists(existingFilePath));
        }
        #endregion

        #region 2 With New File
        [Fact]
        public async Task UpdateDocument_WithNewFile_UpdateDocument()
        {
            var oldFileName = $"{TestDataGenerator.RandomAlphabet(12)}.pdf";
            var (documentId, _) = await CreateTestDocument(fileName: oldFileName);
            var oldFilePath = Path.Combine(BasePath, "Documents", oldFileName);
            var newFileName = $"{TestDataGenerator.RandomAlphabet(12)}.pdf";

            Assert.True(File.Exists(oldFilePath));

            var dto = GetValidUpdateDto(documentId);
            dto.Description = "Updated with new file";
            dto.File = CreateFakeFile(newFileName, new byte[] { 7, 8, 9, 10 });

            var result = await _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto));

            Assert.True(result);
            Assert.False(File.Exists(oldFilePath));
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", newFileName)));
        }
        #endregion

        #region 3 Name Is Null
        [Fact]
        public async Task UpdateDocument_NameIsNull_ThrowValidation()
        {
            var dto = GetValidUpdateDto(1);
            dto.Name = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto));
            });
        }
        #endregion

        #region 4 Name Is Empty
        [Fact]
        public async Task UpdateDocument_NameIsEmpty_ThrowValidation()
        {
            var dto = GetValidUpdateDto(1);
            dto.Name = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto));
            });
        }
        #endregion

        #region 6 Record Does Not Exist
        [Fact]
        public async Task UpdateDocument_DocumentDoesNotExist_ThrowValidation()
        {
            var dto = GetValidUpdateDto(999999);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto)));
        }
        #endregion

        #region 7 Duplicate Name
        [Fact]
        public async Task UpdateDocument_DuplicateName_ThrowValidation()
        {
            var (firstId, _) = await CreateTestDocument();
            var secondName = $"Document-{TestDataGenerator.RandomAlphabet()}";
            await CreateTestDocument(secondName);

            var dto = GetValidUpdateDto(firstId);
            dto.Name = secondName;
            dto.Description = "Updated duplicate attempt";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto)));
        }
        #endregion

        #region 8 Invalid Extension
        [Fact]
        public async Task UpdateDocument_InvalidExtension_ThrowValidation()
        {
            var (documentId, _) = await CreateTestDocument();

            var dto = GetValidUpdateDto(documentId);
            dto.Description = "Updated with invalid file";
            dto.File = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.exe", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.UpdateDocumentCommand(dto)));
        }
        #endregion

    }
}
