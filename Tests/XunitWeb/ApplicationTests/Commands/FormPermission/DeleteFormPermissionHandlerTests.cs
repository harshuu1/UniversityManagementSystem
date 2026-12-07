using Application.Modules.FormPermission.Commands;
using DTOs.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

[Collection("FormPermission")]
public class DeleteFormPermissionHandlerTests : BaseTest
{
    private readonly IMediator _mediator;

    public DeleteFormPermissionHandlerTests()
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

    private async Task<FormPermissionDto> CreateFormPermission()
    {
        var dto = GetValidFormPermission();

        await _mediator.Send(
            new FormPermissionCommands.CreateFormPermissionCommand(dto));

        return dto;
    }

    #region 1 Valid Delete

    [Fact]
    public async Task DeleteFormPermission_ValidFormIdAndRoleId_ReturnTrue()
    {
        var dto = await CreateFormPermission();

        var result = await _mediator.Send(
            new FormPermissionCommands.DeleteFormPermissionCommand(dto.FormId, dto.RoleId));

        Assert.True(result);
    }

    #endregion

    #region 2 Permission Does Not Exist

    [Fact]
    public async Task DeleteFormPermission_NonExistingPermission_ThrowException()
    {
        await Assert.ThrowsAsync<ApplicationException>(() =>
            _mediator.Send(new FormPermissionCommands.DeleteFormPermissionCommand(9999, 9999)));
    }

    #endregion

    #region 3 FormId Zero

    [Fact]
    public async Task DeleteFormPermission_FormIdZero_ThrowArgumentOutOfRange()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _mediator.Send(new FormPermissionCommands.DeleteFormPermissionCommand(0, 1)));
    }

    #endregion

    #region 4 RoleId Zero

    [Fact]
    public async Task DeleteFormPermission_RoleIdZero_ThrowArgumentOutOfRange()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _mediator.Send(new FormPermissionCommands.DeleteFormPermissionCommand(1, 0)));
    }

    #endregion

    #region 5 Delete Already Deleted Permission

    [Fact]
    public async Task DeleteFormPermission_AlreadyDeleted_ThrowException()
    {
        var dto = await CreateFormPermission();

        var firstDelete = await _mediator.Send(
            new FormPermissionCommands.DeleteFormPermissionCommand(dto.FormId, dto.RoleId));

        Assert.True(firstDelete);

        await Assert.ThrowsAsync<ApplicationException>(() =>
            _mediator.Send(new FormPermissionCommands.DeleteFormPermissionCommand(dto.FormId, dto.RoleId)));
    }

    #endregion
}