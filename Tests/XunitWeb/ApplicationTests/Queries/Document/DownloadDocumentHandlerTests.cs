using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace XunitWeb.ApplicationTests.Queries.Document
{
    [Collection("Document")]
    public class DownloadDocumentHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DownloadDocumentHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 File Exists
        [Fact]
        public async Task DownloadDocument_WhenFileExists_ShouldReturnFileContent()
        {
            var fileName = $"{TestDataGenerator.RandomAlphabet(12)}.pdf";
            var folderPath = Path.Combine(BasePath, "Documents");
            Directory.CreateDirectory(folderPath);

            var fileBytes = new byte[] { 1, 2, 3, 4, 5 };
            var filePath = Path.Combine(folderPath, fileName);
            await File.WriteAllBytesAsync(filePath, fileBytes);

            var result = await _mediator.Send(new DownloadDocumentQuery(fileName));

            Assert.Equal(fileName, result.FileName);
            Assert.Equal(fileBytes, result.Content);
        }
        #endregion

        #region 2 File Does Not Exist
        [Fact]
        public async Task DownloadDocument_WhenFileDoesNotExist_ThrowValidation()
        {
            var fileName = $"{TestDataGenerator.RandomAlphabet(12)}.pdf";

            await Assert.ThrowsAsync<FileNotFoundException>(() =>
                _mediator.Send(new DownloadDocumentQuery(fileName)));
        }
        #endregion
    }
}
