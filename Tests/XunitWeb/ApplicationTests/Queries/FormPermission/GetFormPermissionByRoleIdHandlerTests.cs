using Application.Modules.FormPermission.Queries;
using DTOs.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace XunitWeb.ApplicationTests.Queries.FormPermission
{
    [Collection("FormPermission")]
    public class GetFormPermissionByRoleIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetFormPermissionByRoleIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Permissions By RoleId - Data Exists

        [Fact]
        public async Task GetFormPermissionByRoleId_ValidId_ShouldReturnData()
        {
            // Arrange
            int roleId = 6; // ⚠ depends on seeded DB
            var query = new GetFormPermissionByRoleIdQuery(roleId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<FormPermissionDto>>(result);
            Assert.NotEmpty(result);
        }

        #endregion

        #region 2 Get Permissions By RoleId - No Data

        [Fact]
        public async Task GetFormPermissionByRoleId_InvalidId_ShouldReturnEmpty()
        {
            // Arrange
            int roleId = 99999;
            var query = new GetFormPermissionByRoleIdQuery(roleId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<FormPermissionDto>>(result);
            Assert.Empty(result);
        }

        #endregion
    }
}