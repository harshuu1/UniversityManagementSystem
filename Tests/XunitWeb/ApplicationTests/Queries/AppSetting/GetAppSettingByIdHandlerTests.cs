using Application.Modules.AppSetting.Commands;
using Application.Modules.AppSetting.Queries;
using DTOs.AppSetting;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppSetting
{
    [Collection("AppSetting")]
    public class GetAppSettingByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAppSettingByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Setting Exists

        [Fact]
        public async Task GetAppSettingById_SettingExists_ReturnAppSetting()
        {
            // Arrange
            var createCommand = new AppSettingCommands.CreateAppSettingCommand(
                new AppSettingDTO
                {
                    Name = TestDataGenerator.SettingName(),
                    value = 1
                });

            var createdId = await _mediator.Send(createCommand);

            var query = new AppSettingQueries.GetAppSettingByIdQuery(createdId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createdId, result.ID);
        }

        #endregion

        #region 2 Setting Does Not Exist

        [Fact]
        public async Task GetAppSettingById_SettingDoesNotExist_ReturnNull()
        {
            // Arrange
            var query = new AppSettingQueries.GetAppSettingByIdQuery(999999);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}