using Application.Modules.Link.Commands;
using DTOs.Link;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Link
{
    [Collection("Link")]
    public class CreateLinkHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateLinkHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private LinkDto GetValidLink()
        {
            return new LinkDto
            {
                Name = TestDataGenerator.LinkName(),
                Url = "https://xunitlink.com",
                ToolTip = "Integration Test Tooltip"
            };
        }

        #region 1 Valid Link

        [Fact]
        public async Task CreateLink_ValidModelProvided_ReturnCreatedId()
        {
            var model = GetValidLink();

            var result = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(model));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task CreateLink_DuplicateNameProvided_ThrowValidation()
        {
            var model = GetValidLink();

            await _mediator.Send(
                new LinkCommands.CreateLinkCommand(model));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new LinkCommands.CreateLinkCommand(model)));
        }

        #endregion

        #region 3 Name Empty

        [Fact]
        public async Task CreateLink_NameEmpty_ThrowValidation()
        {
            var model = GetValidLink();
            model.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new LinkCommands.CreateLinkCommand(model));
            });
        }

        #endregion

        #region 4 Url Empty

        [Fact]
        public async Task CreateLink_UrlEmpty_ThrowValidation()
        {
            var model = GetValidLink();
            model.Url = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new LinkCommands.CreateLinkCommand(model));
            });
        }

        #endregion

        #region 5 ToolTip Empty

        [Fact]
        public async Task CreateLink_ToolTipEmpty_ThrowValidation()
        {
            var model = GetValidLink();
            model.ToolTip = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new LinkCommands.CreateLinkCommand(model));
            });
        }

        #endregion
    }
}