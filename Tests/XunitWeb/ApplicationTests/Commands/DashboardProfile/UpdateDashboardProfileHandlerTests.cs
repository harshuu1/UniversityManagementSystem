using Application.Modules.DashboardProfile.Commands;
using DTOs.DashboardProfiles;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.DashboardProfile
{
    [Collection("DashboardProfile")]
    public class UpdateDashboardProfileHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateDashboardProfileHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DashboardProfileDTO GetValidDashboardProfile()
        {
            return new DashboardProfileDTO
            {
                Name = TestDataGenerator.DashboardName(),
                Description = "Test dashboard"
            };
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateDashboardProfile_ValidModelProvided_ReturnTrue()
        {
            var createDto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(createDto));

            createDto.Id = createdId;
            createDto.Name = TestDataGenerator.SettingName();
            createDto.Description = "Updated dashboard";

            var result = await _mediator.Send(
                new DashboardProfileCommands.UpdateDashboardProfileCommand(createDto));

            Assert.True(result);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task UpdateDashboardProfile_DuplicateNameProvided_ThrowValidation()
        {
            var dto1 = GetValidDashboardProfile();
            var dto2 = GetValidDashboardProfile();

            var id1 = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto1));

            var id2 = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto2));

            dto2.Id = id2;
            dto2.Name = dto1.Name;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new DashboardProfileCommands.UpdateDashboardProfileCommand(dto2)));
        }

        #endregion

        #region 3 Name Required

        [Fact]
        public async Task UpdateDashboardProfile_EmptyName_ThrowValidation()
        {
            var dto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            dto.Id = createdId;
            dto.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new DashboardProfileCommands.UpdateDashboardProfileCommand(dto));
            });
        }

        #endregion

        #region 4 Null Description

        [Fact]
        public async Task UpdateDashboardProfile_NullDescription_ShouldSucceed()
        {
            var dto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            dto.Id = createdId;
            dto.Name = TestDataGenerator.SettingName();
            dto.Description = null;

            var result = await _mediator.Send(
                new DashboardProfileCommands.UpdateDashboardProfileCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 5 With Relations Lists

        [Fact]
        public async Task UpdateDashboardProfile_WithRelationsLists_ShouldSucceed()
        {
            var dto = GetValidDashboardProfile();

            var createdId = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            dto.Id = createdId;
            dto.Name = TestDataGenerator.SettingName();
            dto.Description = "Updated dashboard";

            dto.ChartConfigurationId = new List<int>();
            dto.KpiId = new List<int>();
            dto.NotificationId = new List<int>();
            dto.LinkId = new List<int>();
            dto.RoleId = new List<int>();

            var result = await _mediator.Send(
                new DashboardProfileCommands.UpdateDashboardProfileCommand(dto));

            Assert.True(result);
        }

        #endregion
    }
}