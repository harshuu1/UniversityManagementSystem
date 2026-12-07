using DTOs.MenuPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.MenuPermission.Commands.MenuPermissionCommands;

namespace XunitWeb.ApplicationTests.Commands.MenuPermission
{
    [Collection("MenuPermission")]
    public class AddUpdateMenuPermissionHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public AddUpdateMenuPermissionHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private UpdateMenuPermissionDto GetValidModel()
        {
            return new UpdateMenuPermissionDto
            {
                PermissionRoleId = 1,
                MenuName = "Dashboard",
                MenuIds = new List<int> { 1, 2, 3 }
            };
        }

        #region 1 Valid Menu Permission

        [Fact]
        public async Task AddUpdateMenuPermission_ValidModelProvided_ReturnTrue()
        {
            var model = GetValidModel();

            var result = await _mediator.Send(
                new AddUpdateMenuPermissionCommand(model));

            Assert.True(result);
        }

        #endregion

        #region 2 PermissionRoleId Zero

        [Fact]
        public async Task AddUpdateMenuPermission_PermissionRoleIdZero_ReturnFalse()
        {
            var model = GetValidModel();
            model.PermissionRoleId = 0;

            var result = await _mediator.Send(
                new AddUpdateMenuPermissionCommand(model));

            Assert.False(result);
        }

        #endregion

        #region 3 Null Command

        [Fact]
        public async Task AddUpdateMenuPermission_NullCommand_ThrowArgumentNullException()
        {
            AddUpdateMenuPermissionCommand? command = null;

            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _mediator.Send(command!));
        }

        #endregion
    }
}