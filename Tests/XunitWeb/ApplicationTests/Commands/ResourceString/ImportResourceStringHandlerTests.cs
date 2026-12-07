using System.ComponentModel.DataAnnotations;
using System.Text;
using DTOs.ResourceString;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;

namespace XunitWeb.ApplicationTests.Commands.ResourceString
{
    [Collection("ResourceString")]
    public class ImportResourceStringHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public ImportResourceStringHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private static IFormFile CreateFormFile(string fileName, string content)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, bytes.Length, "file", fileName)
            {
                Headers = new HeaderDictionary()
            };
        }

        #region 1 File Is Null
        [Fact]
        public async Task ImportResourceString_WhenFileIsNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new ImportResourceStringCommand(null)));
        }
        #endregion

        #region 2 File Is Empty
        [Fact]
        public async Task ImportResourceString_WhenFileIsEmpty_ThrowValidation()
        {
            var stream = new MemoryStream();
            var file = new FormFile(stream, 0, 0, "file", "resources.csv");

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new ImportResourceStringCommand(file)));
        }
        #endregion

        #region 3 Invalid Extension
        [Fact]
        public async Task ImportResourceString_WhenFileExtensionIsInvalid_ShouldReturnFalse()
        {
            var file = CreateFormFile("resources.txt", "invalid");

            var result = await _mediator.Send(new ImportResourceStringCommand(file));

            Assert.False(result);
        }
        #endregion

        
    }
}
