using Application.Modules.Link.Commands;
using Application.Modules.Link.Queries;
using DTOs.Link;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Link
{
    [Collection("Link")]
    public class DeleteLinkHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteLinkHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private LinkDto GetValidLink()
        {
            return new LinkDto
            {
                Name = TestDataGenerator.LinkName(),
                Url = "https://testdelete.com",
                ToolTip = "Delete Test Tooltip"
            };
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeleteLink_ValidIdProvided_ReturnTrue()
        {
            // Arrange
            var createModel = GetValidLink();

            var linkId = await _mediator.Send(
                new LinkCommands.CreateLinkCommand(createModel));

            var command = new LinkCommands.DeleteLinkCommand(linkId);

            // Act
            var result = await _mediator.Send(command);

            // Assert (1) delete success
            Assert.True(result);

            // Assert (2) verify record removed
            var deleted = await _mediator.Send(
                new LinkQueries.GetLinkByIdQuery(linkId));

            Assert.Null(deleted);
        }

        #endregion

        #region 2 Link Does Not Exist

        [Fact]
        public async Task DeleteLink_LinkDoesNotExist_ReturnFalse()
        {
            // Arrange
            var command = new LinkCommands.DeleteLinkCommand(999999);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}