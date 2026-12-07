using Application.Modules.FormPermission.Commands;
using DTOs.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.FormPermission
{
    [Collection("FormPermission")]
    public class UpdateFormPermissionHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateFormPermissionHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private FormPermissionDto GetValidFormPermission()
        {
            var uniqueRoleId = Random.Shared.Next(10000, 99999);

            return new FormPermissionDto
            {
                FormId = 1,
                FormName = "TestForm",
                IsEdit = true,
                IsDelete = false,
                IsView = false,
                RoleId = uniqueRoleId  
            };
        }

        private async Task<int> CreateFormPermission()
        {
            var model = GetValidFormPermission();

            return await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(model));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateFormPermission_ValidData_ReturnTrue()
        {
            var permissionId = await CreateFormPermission();

            var dto = GetValidFormPermission();
            dto.ID = permissionId;
            dto.FormName = "UpdatedFormName";
            dto.IsEdit = false;
            dto.IsDelete = true;

            var result = await _mediator.Send(
                new FormPermissionCommands.UpdateFormPermissionCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 2 Permission Null

        [Fact]
        public async Task UpdateFormPermission_PermissionNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new FormPermissionCommands.UpdateFormPermissionCommand(null)));
        }

        #endregion

        #region 3 FormId Invalid

        [Fact]
        public async Task UpdateFormPermission_FormIdZero_ThrowValidation()
        {
            var permissionId = await CreateFormPermission();
            var dto = GetValidFormPermission();
            dto.ID = permissionId;
            dto.FormId = 0;

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new FormPermissionCommands.UpdateFormPermissionCommand(dto)));
        }

        #endregion

        #region 4 RoleId Invalid

        [Fact]
        public async Task UpdateFormPermission_RoleIdZero_ThrowValidation()
        {
            var permissionId = await CreateFormPermission();
            var dto = GetValidFormPermission();
            dto.ID = permissionId;
            dto.RoleId = 0;

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new FormPermissionCommands.UpdateFormPermissionCommand(dto)));
        }

        #endregion

        #region 5 Permission Does Not Exist

        [Fact]
        public async Task UpdateFormPermission_PermissionDoesNotExist_ReturnFalse()
        {
            var dto = GetValidFormPermission();
            dto.ID = 999999;
            dto.RoleId = 999999;

            var result = await _mediator.Send(
                new FormPermissionCommands.UpdateFormPermissionCommand(dto));

            Assert.False(result);
        }

        #endregion

        #region 6 Duplicate Permission

        [Fact]
        public async Task UpdateFormPermission_DuplicatePermission_ThrowValidation()
        {
            var dto = GetValidFormPermission();

            var permissionId = await _mediator.Send(
                new FormPermissionCommands.CreateFormPermissionCommand(dto));

            dto.ID = permissionId;

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new FormPermissionCommands.UpdateFormPermissionCommand(dto)));
        }

        #endregion
    }
}