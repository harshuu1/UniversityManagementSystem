using Application.Modules.DashboardProfile.Commands;
using DTOs.DashboardProfiles;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.DashboardProfile
{
    [Collection("DashboardProfile")]
    public class DeleteDashboardProfileHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteDashboardProfileHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region Helper Methods

        private DashboardProfileDTO GetValidDashboardProfile()
        {
            return new DashboardProfileDTO
            {
                Name = TestDataGenerator.DashboardName(),
                Description = "Test dashboard"
            };
        }

        #endregion

        #region 1 Delete Valid DashboardProfile

        [Fact]
        public async Task DeleteDashboardProfile_ValidId_ShouldSucceed()
        {
            // Arrange
            var dto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            var command =
                new DashboardProfileCommands.DeleteDashboardProfileCommand(createdId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Delete Invalid DashboardProfile

        [Fact]
        public async Task DeleteDashboardProfile_InvalidId_ShouldFail()
        {
            // Arrange
            var command =
                new DashboardProfileCommands.DeleteDashboardProfileCommand(-1);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region 3 Delete Already Deleted DashboardProfile

        [Fact]
        public async Task DeleteDashboardProfile_AlreadyDeleted_ShouldFail()
        {
            // Arrange
            var dto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            var command =
                new DashboardProfileCommands.DeleteDashboardProfileCommand(createdId);

            await _mediator.Send(command);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}