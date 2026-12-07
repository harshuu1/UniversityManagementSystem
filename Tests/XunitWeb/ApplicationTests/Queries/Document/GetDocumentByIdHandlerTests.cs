using DTOs.Document;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Document.Commands.DocumentCommands;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace XunitWeb.ApplicationTests.Queries.Document
{
    [Collection("Document")]
    public class GetDocumentByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetDocumentByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DocumentDto GetValidDto()
        {
            return new DocumentDto
            {
                Name = $"Document-{TestDataGenerator.RandomAlphabet()}",
                Description = "Query test document",
                File = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.pdf", new byte[] { 1, 2, 3, 4 })
            };
        }

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 Record Does Not Exist
        [Fact]
        public async Task GetDocumentById_WhenRecordDoesNotExist_ShouldReturnNull()
        {
            var query = new GetDocumentByIdQuery(999999);

            var result = await _mediator.Send(query);

            Assert.Null(result);
        }
        #endregion

        #region 2 Record Exists
        [Fact]
        public async Task GetDocumentById_WhenRecordExists_ShouldReturnDocument()
        {
            var dto = GetValidDto();

            var id = await _mediator.Send(new CreateDocumentCommand(dto));

            var result = await _mediator.Send(new GetDocumentByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result!.ID);
        }
        #endregion

        
    }
}
