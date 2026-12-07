//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.DependencyInjection;
//using System.Text;
//using Xunit;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class DownloadJsonFileRestPullIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public DownloadJsonFileRestPullIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task DownloadJsonTemplate_REST_PULL_Returns_FileResult()
//        {
//            // Arrange
//            int integrationId = 1; // must exist in test DB
//            bool isPush = false;

//            var query = new DownloadJsonTemplateQuery(integrationId, isPush);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<FileContentResult>(result);

//            var fileResult = result as FileContentResult;

//            Assert.NotNull(fileResult);
//            Assert.Equal("application/json", fileResult.ContentType);
//            Assert.EndsWith(".json", fileResult.FileDownloadName);
//            Assert.NotEmpty(fileResult.FileContents);
//        }

//        [Fact]
//        public async Task DownloadJsonTemplate_REST_PUSH_Returns_FileResult()
//        {
//            // Arrange
//            int integrationId = 1; // must exist in test DB
//            bool isPush = true;

//            var query = new DownloadJsonTemplateQuery(integrationId, isPush);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<FileContentResult>(result);

//            var fileResult = result as FileContentResult;

//            Assert.NotNull(fileResult);
//            Assert.Equal("application/json", fileResult.ContentType);
//            Assert.EndsWith(".json", fileResult.FileDownloadName);
//            Assert.NotEmpty(fileResult.FileContents);
//        }

//        [Fact]
//        public async Task DownloadJsonTemplate_InvalidIntegrationId_Throws_FileNotFoundException()
//        {
//            // Arrange
//            int integrationId = -999; // non-existing ID
//            bool isPush = false;

//            var query = new DownloadJsonTemplateQuery(integrationId, isPush);

//            // Act & Assert
//            await Assert.ThrowsAsync<FileNotFoundException>(
//                async () => await _mediator.Send(query)
//            );
//        }

//        [Fact]
//        public async Task DownloadJsonTemplate_FileName_Defaults_When_Null()
//        {
//            // Arrange
//            int integrationId = 1; // record where JsonFileName is NULL
//            bool isPush = false;

//            var query = new DownloadJsonTemplateQuery(integrationId, isPush);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var fileResult = Assert.IsType<FileContentResult>(result);
//            Assert.Equal("response-template.json", fileResult.FileDownloadName);
//        }
//    }
//}
