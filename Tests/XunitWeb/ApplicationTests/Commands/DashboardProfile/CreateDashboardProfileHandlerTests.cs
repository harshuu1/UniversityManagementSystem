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
    public class CreateDashboardProfileHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateDashboardProfileHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DashboardProfileDTO GetValidDashboardProfile()
        {
            return new DashboardProfileDTO
            {
                Name = TestDataGenerator.DashboardName(),
                Description = "Test dashboard profile"
            };
        }

        #region 1 Valid DashboardProfile

        [Fact]
        public async Task CreateDashboardProfile_ValidModelProvided_ReturnCreatedId()
        {
            var dto = GetValidDashboardProfile();

            var result = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task CreateDashboardProfile_DuplicateNameProvided_ThrowValidation()
        {
            var dto = GetValidDashboardProfile();

            await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(
                    new DashboardProfileCommands.CreateDashboardProfileCommand(dto)));
        }

        #endregion

        #region 3 Null Description

        [Fact]
        public async Task CreateDashboardProfile_NullDescription_ShouldSucceed()
        {
            var dto = GetValidDashboardProfile();
            dto.Description = null;

            var result = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 4 With Relations Lists

        [Fact]
        public async Task CreateDashboardProfile_WithRelationsLists_ShouldSucceed()
        {
            var dto = GetValidDashboardProfile();
            dto.ChartConfigurationId = new List<int>();
            dto.KpiId = new List<int>();
            dto.NotificationId = new List<int>();
            dto.LinkId = new List<int>();
            dto.RoleId = new List<int>();

            var result = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 5 Name Required

        [Fact]
        public async Task CreateDashboardProfile_NameEmpty_ThrowValidation()
        {
            var dto = GetValidDashboardProfile();
            dto.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(
                    new DashboardProfileCommands.CreateDashboardProfileCommand(dto));
            });
        }

        #endregion
    }
}