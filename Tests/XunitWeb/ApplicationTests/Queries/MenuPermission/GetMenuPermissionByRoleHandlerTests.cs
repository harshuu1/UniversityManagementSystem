using DTOs.MenuPermission;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;

namespace XunitWeb.ApplicationTests.Queries.MenuPermission
{
    [Collection("MenuPermission")]
    public class GetMenuPermissionByRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public GetMenuPermissionByRoleHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _configuration = Services.GetRequiredService<IConfiguration>();
        }

        #region 1 Get Menu Permissions By Role When Found

        [Fact]
        public async Task GetMenuPermissionByRole_WhenFound_ShouldReturnList()
        {
            int roleId = 0;

            using (var connection = new SqlConnection(
                _configuration.GetConnectionString("TestDb")))
            {
                await connection.OpenAsync();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT TOP 1 PermissionRoleId FROM admin.MenuPermission";

                var result = await cmd.ExecuteScalarAsync();

                Assert.NotNull(result);

                roleId = Convert.ToInt32(result);
            }

            var response = await _mediator.Send(
                new GetMenuPermissionByRoleQuery(roleId));

            Assert.NotNull(response);
            Assert.IsAssignableFrom<List<MenuPermissionDto>>(response);
        }

        #endregion


        #region 2 Get Menu Permissions By Role When Not Found

        [Fact]
        public async Task GetMenuPermissionByRole_WhenRoleNotExist_ShouldReturnEmptyList()
        {
            var result = await _mediator.Send(
                new GetMenuPermissionByRoleQuery(int.MaxValue));

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}