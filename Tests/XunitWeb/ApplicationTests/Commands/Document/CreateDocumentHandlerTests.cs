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

    public class CreateDocumentHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateDocumentHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private DocumentDto GetValidDocumentDto(string? name = null, string? fileName = null)
        {
            return new DocumentDto
            {
                Name = name ?? $"Document-{TestDataGenerator.RandomAlphabet()}",
                Description = "Test document",
                File = CreateFakeFile(fileName ?? $"{TestDataGenerator.RandomAlphabet()}.pdf", new byte[] { 1, 2, 3, 4 })
            };
        }

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 Valid Model
        [Fact]
        public async Task CreateDocument_ValidModelProvided_InsertDocument()
        {
            var dto = GetValidDocumentDto();

            var id = await _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto));

            Assert.True(id > 0);
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", dto.File!.FileName)));
        }
        #endregion

        #region 2 Name Is Null
        [Fact]
        public async Task CreateDocument_NameIsNull_ThrowValidation()
        {
            var dto = GetValidDocumentDto();
            dto.Name = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto));
            });
        }
        #endregion

        #region 3 Name Is Empty
        [Fact]
        public async Task CreateDocument_NameIsEmpty_ThrowValidation()
        {
            var dto = GetValidDocumentDto();
            dto.Name = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto));
            });
        }
        #endregion

        #region 4 DocumentIsNull
        [Fact]
        public async Task CreateDocument_DocumentIsNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.CreateDocumentCommand(null!)));
        }
        #endregion

        #region 5 File Missing
        [Fact]
        public async Task CreateDocument_FileMissing_ThrowValidation()
        {
            var dto = GetValidDocumentDto();
            dto.File = null;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto)));
        }
        #endregion

        #region 6 Empty File
        [Fact]
        public async Task CreateDocument_EmptyFile_ThrowValidation()
        {
            var dto = GetValidDocumentDto();
            dto.File = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.pdf", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto)));
        }
        #endregion

        #region 7 Invalid Extension
        [Fact]
        public async Task CreateDocument_InvalidExtension_ThrowValidation()
        {
            var dto = GetValidDocumentDto(fileName: $"{TestDataGenerator.RandomAlphabet(12)}.exe");

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto)));
        }
        #endregion

        #region 8 Duplicate Name
        [Fact]
        public async Task CreateDocument_DuplicateName_ThrowValidation()
        {
            var documentName = $"Document-{TestDataGenerator.RandomAlphabet()}";
            await _mediator.Send(new DocumentCommands.CreateDocumentCommand(
                GetValidDocumentDto(documentName, $"{TestDataGenerator.RandomAlphabet(12)}.pdf")));

            var duplicateDto = GetValidDocumentDto(documentName, $"{TestDataGenerator.RandomAlphabet(12)}.pdf");

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new DocumentCommands.CreateDocumentCommand(duplicateDto)));
        }
        #endregion

    
    }
}
