using Entities.Models.Menu;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;

namespace XunitWeb.ApplicationTests.Queries.MenuPermission
{
    [Collection("MenuPermission")]
    public class DynamicMenuQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DynamicMenuQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Dynamic Menu

        [Fact]
        public async Task DynamicMenuQuery_ShouldReturnMenuList()
        {
            var result = await _mediator.Send(new DynamicMenuQuery());

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<MenuItemModel>>(result);
        }

        #endregion
    }
}