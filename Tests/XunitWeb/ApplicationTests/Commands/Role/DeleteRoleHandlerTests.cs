using Application.Modules.Role.Commands;
using Application.Modules.DashboardProfile.Queries;
using DTOs.Role;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.Role
{
    [Collection("Role")]
    public class DeleteRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteRoleHandlerTests()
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
                Description = "Role to delete",
                DashboardProfileId = dashboardId,
                IsAdministrator = false
            };

            return await _mediator.Send(new CreateRoleCommand(dto));
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeleteRole_ValidIdProvided_ReturnTrue()
        {
            // Arrange
            var dashboardId = await GetDashboardProfileId();
            var roleId = await CreateRole(dashboardId);

            var command = new DeleteRoleCommand(roleId);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region 2 Invalid Id

        [Fact]
        public async Task DeleteRole_InvalidIdProvided_ReturnFalse()
        {
            // Arrange
            var command = new DeleteRoleCommand(-1);

            // Act
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}