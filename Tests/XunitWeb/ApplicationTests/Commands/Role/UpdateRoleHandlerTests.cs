using Application.Modules.Role.Commands;
using Application.Modules.DashboardProfile.Queries;
using DTOs.Role;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Role
{
    [Collection("Role")]
    public class UpdateRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateRoleHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetDashboardProfileId()
        {
            var dashboards = await _mediator.Send(
                new DashboardProfileQueries.GetAllDashboardProfilesQuery());

            return dashboards.First().Id;
        }

        private async Task<int> CreateRole(int dashboardId)
        {
            var dto = new RoleDTO
            {
                Name = TestDataGenerator.RoleName(),
                Description = "Initial Role",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            return await _mediator.Send(new CreateRoleCommand(dto));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateRole_ValidModelProvided_ReturnTrue()
        {
            // Arrange
            var dashboardId = await GetDashboardProfileId();
            var roleId = await CreateRole(dashboardId);

            var dto = new RoleDTO
            {
                ID = roleId,
                Name = TestDataGenerator.RoleName(),
                Description = "Updated via handler",
                DashboardProfileId = dashboardId,
                IsAdministrator = true
            };

            var command = new UpdateRoleCommand(dto);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task UpdateRole_DuplicateNameProvided_ThrowValidation()
        {
            var dashboardId = await GetDashboardProfileId();

            var role1 = await CreateRole(dashboardId);
            var role2 = await CreateRole(dashboardId);

            var dto = new RoleDTO
            {
                ID = role2,
                Name = "RoleDuplicateTest",
                Description = "Duplicate test",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            await _mediator.Send(new UpdateRoleCommand(new RoleDTO
            {
                ID = role1,
                Name = dto.Name,
                Description = "Role1",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            }));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateRoleCommand(dto)));
        }

        #endregion

        #region 3 Invalid DashboardProfile

        [Fact]
        public async Task UpdateRole_InvalidDashboardProfileId_ThrowValidation()
        {
            var dashboardId = await GetDashboardProfileId();
            var roleId = await CreateRole(dashboardId);

            var dto = new RoleDTO
            {
                ID = roleId,
                Name = TestDataGenerator.RoleName(),
                Description = "Invalid dashboard",
                DashboardProfileId = 0,
                IsAdministrator = false
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateRoleCommand(dto));
            });
        }

        #endregion

        #region 4 Null Description

        [Fact]
        public async Task UpdateRole_NullDescription_ShouldSucceed()
        {
            var dashboardId = await GetDashboardProfileId();
            var roleId = await CreateRole(dashboardId);

            var dto = new RoleDTO
            {
                ID = roleId,
                Name = TestDataGenerator.RoleName(),
                Description = null,
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            var result = await _mediator.Send(new UpdateRoleCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 5 Name Required

        [Fact]
        public async Task UpdateRole_NameEmpty_ThrowValidation()
        {
            var dashboardId = await GetDashboardProfileId();
            var roleId = await CreateRole(dashboardId);

            var dto = new RoleDTO
            {
                ID = roleId,
                Name = "",
                Description = "Test",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateRoleCommand(dto));
            });
        }

        #endregion
    }
}