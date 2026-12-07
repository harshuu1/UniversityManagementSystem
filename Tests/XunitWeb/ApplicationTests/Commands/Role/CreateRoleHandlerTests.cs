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
    public class CreateRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateRoleHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetDashboardProfileId()
        {
            var dashboards = await _mediator.Send(
                new DashboardProfileQueries.GetAllDashboardProfilesQuery());

            return dashboards.First().Id;
        }

        private async Task<RoleDTO> GetValidRole()
        {
            var dashboardId = await GetDashboardProfileId();

            return new RoleDTO
            {
                Name = TestDataGenerator.RoleName(),
                Description = "Test Role",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };
        }

        #region 1 Valid Role Creation

        [Fact]
        public async Task CreateRole_ValidModelProvided_ReturnCreatedId()
        {
            var dto = await GetValidRole();

            var command = new CreateRoleCommand(dto);

            var result = await _mediator.Send(command);

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task CreateRole_DuplicateNameProvided_ThrowValidation()
        {
            var dto = await GetValidRole();

            await _mediator.Send(new CreateRoleCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateRoleCommand(dto)));
        }

        #endregion

        #region 3 DashboardProfile Invalid

        [Fact]
        public async Task CreateRole_DashboardProfileIdInvalid_ThrowValidation()
        {
            var dto = new RoleDTO
            {
                Name = TestDataGenerator.RoleName(),
                Description = "Invalid DashboardProfile",
                DashboardProfileId = 0,
                IsAdministrator = false
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateRoleCommand(dto));
            });
        }

        #endregion

        #region 4 Name Contains SuperAdmin

        [Fact]
        public async Task CreateRole_NameContainsSuperAdmin_ThrowValidation()
        {
            var dashboardId = await GetDashboardProfileId();

            var dto = new RoleDTO
            {
                Name = "superadmin role",
                Description = "Invalid role",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateRoleCommand(dto)));
        }

        #endregion

        #region 5 Null Description

        [Fact]
        public async Task CreateRole_NullDescription_ShouldSucceed()
        {
            var dto = await GetValidRole();
            dto.Description = null;

            var command = new CreateRoleCommand(dto);

            var result = await _mediator.Send(command);

            Assert.True(result > 0);
        }

        #endregion

        #region 6 Name Required

        [Fact]
        public async Task CreateRole_NameEmpty_ThrowValidation()
        {
            var dashboardId = await GetDashboardProfileId();

            var dto = new RoleDTO
            {
                Name = "",
                Description = "Test Role",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateRoleCommand(dto));
            });
        }

        #endregion
    }
}