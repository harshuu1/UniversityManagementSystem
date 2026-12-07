using Application.Modules.Link.Commands;
using Application.Modules.Link.Queries;
using DTOs.Link;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Link
{
    [Collection("Link")]
    public class UpdateLinkHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateLinkHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private LinkDto GetValidLink()
        {
            return new LinkDto
            {
                Name = TestDataGenerator.LinkName(),
                Url = "https://originallink.com",
                ToolTip = "Original Tooltip"
            };
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateLink_ValidModelProvided_UpdateExistingRecord()
        {
            // Arrange
            var createModel = GetValidLink();

            var linkId = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(createModel));

            var updateModel = new LinkDto
            {
                ID = linkId,
                Name = TestDataGenerator.LinkName(), 
                Url = "https://updatedlink.com",
                ToolTip = "Updated Tooltip"
            };

            var updateCommand = new LinkCommands.UpdateLinkCommand(updateModel);

            // Act
            var result = await _mediator.Send(updateCommand);

            // Assert
            Assert.True(result);

            var updated = await _mediator.Send(
                new LinkQueries.GetLinkByIdQuery(linkId));

            Assert.NotNull(updated);
            Assert.Equal(updateModel.Name, updated.Name);
            Assert.Equal("https://updatedlink.com", updated.Url);
            Assert.Equal("Updated Tooltip", updated.ToolTip);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task UpdateLink_DuplicateNameProvided_ThrowValidation()
        {
            // Arrange
            var link1 = GetValidLink();
            var link2 = GetValidLink();

            var id1 = await _mediator.Send(new LinkCommands.CreateLinkCommand(link1));
            var id2 = await _mediator.Send(new LinkCommands.CreateLinkCommand(link2));

            var updateModel = new LinkDto
            {
                ID = id2,
                Name = link1.Name,
                Url = "https://updated.com",
                ToolTip = "Updated Tooltip"
            };

            var command = new LinkCommands.UpdateLinkCommand(updateModel);

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 3 Name Required

        [Fact]
        public async Task UpdateLink_NameEmpty_ThrowValidation()
        {
            var createModel = GetValidLink();
            var linkId = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(createModel));

            var updateModel = new LinkDto
            {
                ID = linkId,
                Name = "",
                Url = "https://updated.com",
                ToolTip = "Updated Tooltip"
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(updateModel);
                await _mediator.Send(new LinkCommands.UpdateLinkCommand(updateModel));
            });
        }

        #endregion

        #region 4 Url Required

        [Fact]
        public async Task UpdateLink_UrlEmpty_ThrowValidation()
        {
            var createModel = GetValidLink();
            var linkId = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(createModel));

            var updateModel = new LinkDto
            {
                ID = linkId,
                Name = TestDataGenerator.LinkName(),
                Url = "",
                ToolTip = "Updated Tooltip"
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(updateModel);
                await _mediator.Send(new LinkCommands.UpdateLinkCommand(updateModel));
            });
        }

        #endregion

        #region 5 ToolTip Required

        [Fact]
        public async Task UpdateLink_ToolTipEmpty_ThrowValidation()
        {
            var createModel = GetValidLink();
            var linkId = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(createModel));

            var updateModel = new LinkDto
            {
                ID = linkId,
                Name = TestDataGenerator.LinkName(),
                Url = "https://updated.com",
                ToolTip = ""
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(updateModel);
                await _mediator.Send(new LinkCommands.UpdateLinkCommand(updateModel));
            });
        }

        #endregion
    }
}