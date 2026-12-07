using Application.Modules.Document.Commands;
using DTOs.Document;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Document
{
    [Collection("Document")]
    public class DeleteDocumentHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteDocumentHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DocumentDto GetValidDto(string? name = null, string? fileName = null)
        {
            return new DocumentDto
            {
                Name = name ?? $"Document-{TestDataGenerator.RandomAlphabet()}",
                Description = "Document to delete",
                File = CreateFakeFile(fileName ?? $"{TestDataGenerator.RandomAlphabet(12)}.pdf", new byte[] { 1, 2, 3, 4 })
            };
        }

        private async Task<int> CreateTestDocument(string? name = null, string? fileName = null)
        {
            var dto = GetValidDto(name, fileName);

            return await _mediator.Send(new DocumentCommands.CreateDocumentCommand(dto));
        }

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 Valid Delete
        [Fact]
        public async Task DeleteDocument_ValidDocument_DeleteDocument()
        {
            var fileName = $"{TestDataGenerator.RandomAlphabet(12)}.pdf";
            var documentId = await CreateTestDocument(fileName: fileName);
            var filePath = Path.Combine(BasePath, "Documents", fileName);

            var result = await _mediator.Send(new DocumentCommands.DeleteDocumentCommand(documentId));

            Assert.True(result);
            Assert.False(File.Exists(filePath));
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task DeleteDocument_DocumentDoesNotExist_ReturnFalse()
        {
            var result = await _mediator.Send(new DocumentCommands.DeleteDocumentCommand(999999));

            Assert.False(result);
        }
        #endregion

    }
}
