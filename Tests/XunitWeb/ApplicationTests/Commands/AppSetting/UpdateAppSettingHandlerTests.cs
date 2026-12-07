using Application.Modules.AppSetting.Commands;
using DTOs.AppSetting;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.AppSetting
{
    [Collection("AppSetting")]
    public class UpdateAppSettingHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateAppSettingHandlerTests()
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

        #region 1 Valid Update

        [Fact]
        public async Task UpdateAppSetting_ValidModelProvided_ReturnTrue()
        {
            // Arrange
            var setting = GetValidSetting();

            var createdId = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            setting.ID = createdId;
            setting.value = 2;

            var command = new AppSettingCommands.UpdateAppSettingCommand(setting);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Setting Does Not Exist

        [Fact]
        public async Task UpdateAppSetting_SettingDoesNotExist_ReturnFalse()
        {
            var setting = GetValidSetting();
            setting.ID = 999999;

            var command = new AppSettingCommands.UpdateAppSettingCommand(setting);

            var result = await _mediator.Send(command);

            Assert.False(result);
        }

        #endregion

        #region 3 Invalid Value

        [Fact]
        public async Task UpdateAppSetting_InvalidValueProvided_ThrowValidation()
        {
            var setting = GetValidSetting();

            var createdId = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            setting.ID = createdId;
            setting.value = -1;

            var command = new AppSettingCommands.UpdateAppSettingCommand(setting);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion

        #region 4 Name Required

        [Fact]
        public async Task UpdateAppSetting_NameEmpty_ThrowValidation()
        {
            var setting = GetValidSetting();
            var createdId = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            setting.ID = createdId;
            setting.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(setting);
                await _mediator.Send(new AppSettingCommands.UpdateAppSettingCommand(setting));
            });
        }

        #endregion

        #region 5 Value Required

        [Fact]
        public async Task UpdateAppSetting_ValueZeroRequired_ThrowValidation()
        {
            var setting = GetValidSetting();
            var createdId = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            setting.ID = createdId;
            setting.value = 0;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(setting);
                await _mediator.Send(new AppSettingCommands.UpdateAppSettingCommand(setting));
            });
        }

        #endregion
    }
}