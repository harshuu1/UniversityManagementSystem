using DTOs.Document;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Document.Commands.DocumentCommands;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace XunitWeb.ApplicationTests.Queries.Document
{
    [Collection("Document")]
    public class GetDocumentsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetDocumentsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DocumentDto GetValidDto(string? name = null)
        {
            return new DocumentDto
            {
                Name = name ?? $"Document-{TestDataGenerator.RandomAlphabet()}",
                Description = "Paged query test document",
                File = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.pdf", new byte[] { 1, 2, 3, 4 })
            };
        }
        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 Valid Request
        [Fact]
        public async Task GetDocuments_WhenRequestIsValid_ShouldReturnResponse()
        {
            var createDto = GetValidDto();

            var id = await _mediator.Send(new CreateDocumentCommand(createDto));
            var query = new GetDocumentsQuery(new Request
            {
                Skip = 0,
                Take = 10
            });

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }
        #endregion

     
    }
}
