using Application.Modules.AppSetting.Commands;
using DTOs.AppSetting;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppSetting
{
    [Collection("AppSetting")]
    public class DeleteAppSettingHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteAppSettingHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private AppSettingDTO GetValidSetting()
        {
            return new AppSettingDTO
            {
                Name = TestDataGenerator.SettingName(),
                value = 1
            };
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeleteAppSetting_ValidIdProvided_ReturnTrue()
        {
            // Arrange
            var setting = GetValidSetting();

            var createdId = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            var deleteCommand =
                new AppSettingCommands.DeleteAppSettingCommand(createdId);

            // Act
            var result = await _mediator.Send(deleteCommand);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Setting Does Not Exist

        [Fact]
        public async Task DeleteAppSetting_SettingDoesNotExist_ReturnFalse()
        {
            // Arrange
            var deleteCommand =
                new AppSettingCommands.DeleteAppSettingCommand(999999);

            // Act
            var result = await _mediator.Send(deleteCommand);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}