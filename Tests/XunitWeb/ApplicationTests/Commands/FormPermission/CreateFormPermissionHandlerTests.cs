using Application.Modules.FormPermission.Commands;
using DTOs.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.FormPermission
{
    [Collection("FormPermission")]
    public class CreateFormPermissionHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private static int _roleSeed = 1;

        public CreateFormPermissionHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private FormPermissionDto GetValidFormPermission()
        {
            return new FormPermissionDto
            {
                FormId = 1,
                FormName = "TestForm",
                IsEdit = true,
                IsDelete = false,
                IsView = false,
                RoleId = Interlocked.Increment(ref _roleSeed)
            };
        }

        #region 1 Valid Form Permission

        [Fact]
        public async Task CreateFormPermission_ValidData_ReturnCreatedId()
        {
            var dto = GetValidFormPermission();

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Permission Null

        [Fact]
        public async Task CreateFormPermission_PermissionNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new FormPermissionCommands.CreateFormPermissionCommand(null)));
        }

        #endregion

        #region 3 FormId Invalid

        [Fact]
        public async Task CreateFormPermission_FormIdZero_ThrowValidation()
        {
            var dto = GetValidFormPermission();
            dto.FormId = 0;

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new FormPermissionCommands.CreateFormPermissionCommand(dto)));
        }

        #endregion

        #region 4 RoleId Invalid

        [Fact]
        public async Task CreateFormPermission_RoleIdZero_ThrowValidation()
        {
            var dto = GetValidFormPermission();
            dto.RoleId = 0;

            await Assert.ThrowsAsync<ApplicationException>(() =>  
                _mediator.Send(new FormPermissionCommands.CreateFormPermissionCommand(dto)));
        }

        #endregion

        #region 5 Edit Only Permission

        [Fact]
        public async Task CreateFormPermission_EditTrue_DeleteFalse_ViewFalse_ReturnId()
        {
            var dto = GetValidFormPermission();
            dto.FormName = "EditOnlyForm";
            dto.IsEdit = true;
            dto.IsDelete = false;
            dto.IsView = false;

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 6 Edit And Delete Permission

        [Fact]
        public async Task CreateFormPermission_EditDeleteTrue_ViewFalse_ReturnId()
        {
            var dto = GetValidFormPermission();
            dto.FormName = "EditDeleteForm";
            dto.IsEdit = true;
            dto.IsDelete = true;
            dto.IsView = false;

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 7 View Only Permission

        [Fact]
        public async Task CreateFormPermission_ViewOnly_ReturnId()
        {
            var dto = GetValidFormPermission();
            dto.FormName = "ViewOnlyForm";
            dto.IsEdit = false;
            dto.IsDelete = false;
            dto.IsView = true;

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 8 All Permissions (Edit + Delete)

        [Fact]
        public async Task CreateFormPermission_AllPermissionsTrue_ReturnId()
        {
            var dto = GetValidFormPermission();
            dto.FormName = "AllPermissionsForm";
            dto.IsEdit = true;
            dto.IsDelete = true;
            dto.IsView = false; 

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 9 All Permissions False

        [Fact]
        public async Task CreateFormPermission_AllPermissionsFalse_ReturnId()
        {
            var dto = GetValidFormPermission();
            dto.FormName = "NoPermissionsForm";
            dto.IsEdit = false;
            dto.IsDelete = false;
            dto.IsView = false;

            var result = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 10 Duplicate Permission

        [Fact]
        public async Task CreateFormPermission_DuplicatePermission_ThrowValidation()
        {
            var dto = GetValidFormPermission();

            await _mediator.Send(new FormPermissionCommands.CreateFormPermissionCommand(dto));

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new FormPermissionCommands.CreateFormPermissionCommand(dto)));
        }

        #endregion
    }
}