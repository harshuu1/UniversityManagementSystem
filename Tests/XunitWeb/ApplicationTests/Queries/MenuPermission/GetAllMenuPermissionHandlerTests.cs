using Dapper;
using Entities.Models.MenuPermission;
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
    public class GetAllMenuPermissionHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllMenuPermissionHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All Menu Permissions

        [Fact]
        public async Task GetAllMenuPermission_ShouldReturnList()
        {
            var result = await _mediator.Send(new GetAllMenuPermissionQuery());

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<MenuPermissionModel>>(result);
        }

        #endregion
    }
}