using Application.Modules.AppSetting.Commands;
using Application.Modules.AppSetting.Queries;
using DTOs.AppSetting;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppSetting
{
    [Collection("AppSetting")]
    public class GetAppSettingsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAppSettingsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get AppSettings When Records Exist

        [Fact]
        public async Task GetAppSettings_RecordsExist_ShouldReturnData()
        {
            // Arrange
            await _mediator.Send(new AppSettingCommands.CreateAppSettingCommand(
                new AppSettingDTO
                {
                    Name = $"Setting_{Guid.NewGuid()}",
                    value = 1
                }));

            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var query = new AppSettingQueries.GetAppSettingsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        #endregion

        #region 2 Get AppSettings With No Matching Records

        [Fact]
        public async Task GetAppSettings_NoMatch_ShouldReturnEmpty()
        {
            // Arrange
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var query = new AppSettingQueries.GetAppSettingsQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Data);
        }

        #endregion
    }
}