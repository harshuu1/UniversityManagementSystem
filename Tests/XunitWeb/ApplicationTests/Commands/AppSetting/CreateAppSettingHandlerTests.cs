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
    public class CreateAppSettingHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateAppSettingHandlerTests()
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

        #region 1 Valid AppSetting

        [Fact]
        public async Task CreateAppSetting_ValidModelProvided_ReturnCreatedId()
        {
            var setting = GetValidSetting();

            var result = await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task CreateAppSetting_DuplicateNameProvided_ThrowValidation()
        {
            var setting = GetValidSetting();

            await _mediator.Send(
                new AppSettingCommands.CreateAppSettingCommand(setting));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(setting)));
        }

        #endregion

        #region 3 Value Zero

        [Fact]
        public async Task CreateAppSetting_ValueZero_ThrowValidation()
        {
            var setting = GetValidSetting();
            setting.value = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(setting)));
        }

        #endregion

        #region 4 Value Negative

        [Fact]
        public async Task CreateAppSetting_ValueNegative_ThrowValidation()
        {
            var setting = GetValidSetting();
            setting.value = -5;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(setting)));
        }

        #endregion

        #region 5 Name Required

        [Fact]
        public async Task CreateAppSetting_NameEmpty_ThrowValidation()
        {
            var setting = GetValidSetting();
            setting.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(setting);
                await _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(setting));
            });
        }

        #endregion

        #region 6 Value Required

        [Fact]
        public async Task CreateAppSetting_ValueZeroRequired_ThrowValidation()
        {
            var setting = GetValidSetting();
            setting.value = 0;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(setting);
                await _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(setting));
            });
        }

        #endregion
    }
}