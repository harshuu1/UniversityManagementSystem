using DTOs.AppUser;
using Entities.Models.AppUser;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.AppUser.Commands.AppUserCommands;
using static Application.Modules.AppUser.Queries.AppUserQueries;

namespace ClientAdmin.Api.Controllers;

[Authorize]
[Route("/app-users")]
[ApiController]
public class AppUserController(ISender sender) : ControllerBase
{
    #region GET

    /// <summary>
    /// Get all users.
    /// </summary>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await sender.Send(new GetAllAppUsersQuery()));
    }

    /// <summary>
    /// Get user by id
    /// </summary>
    /// <param name="id"></param>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await sender.Send(new GetAppUserByIdQuery(id)));
    }
    #region Not used because no references were found

    // This API is not used because no references were found in the solution.
    // Kept for possible future use or backward compatibility.

    /// <summary>
    /// Get filtered users list
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> GetFilteredUsers([FromBody] Request request)
    {
        return Ok(await sender.Send(new GetFilteredUsersQuery(request)));
    }

    ///// <summary>
    ///// Checks email already exists (for validation).
    ///// </summary>
    ///// <param name="email"></param>
    ///// <param name="userId"></param>
    //[HttpGet("/emails/existence")]
    //public async Task<IActionResult> CheckEmailExists([FromQuery] string email, [FromQuery] int userId = 0)
    //{
    //    return Ok(await sender.Send(new CheckEmailExists(email, userId)));
    //}

    #endregion
    /// <summary>
    /// Get non admin users by role
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpGet("role/{roleId}/non-admin")]
    public async Task<IActionResult> GetNonAdminUsersByRole(int roleId)
    {
        return Ok(await sender.Send(new GetNonAdminUsersByRoleQuery(roleId)));
    }

    /// <summary>
    /// Get non admin users excluding role
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpGet("non-admin/exclude-role")]
    public async Task<IActionResult> GetNonAdminUsersExcludingRole([FromQuery] int roleId)
    {
        return Ok(await sender.Send(new GetNonAdminUsersExcludingRoleQuery(roleId)));
    }



    #endregion GET

    #region POST & PUT

    /// <summary>
    /// Update user role
    /// </summary>
    ///// <param name="roleId"></param>
    ///// <param name="userIds"></param>
    ///// <returns></returns>
    [HttpPost("/roles/app-users/")]
    public async Task<IActionResult> AssignUsersToRole([FromBody] AssignUsersRequest request)
    {
        return Ok(await sender.Send(new AssignUsersToRoleCommand(request)));
    }

    /// <summary>
    /// Create user
    /// </summary>
    /// <param name="appUser"></param>
    /// <returns></returns>
    [HttpPost("/app-user")]
    public async Task<IActionResult> Create(AppUserDTO appUser)
    {
        return Ok(await sender.Send(new CreateAppUserCommand(appUser)));
    }

    /// <summary>
    /// Update user
    /// </summary>
    /// <param name="appUser"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] AppUserDTO appUser)
    {
        return Ok(await sender.Send(new UpdateAppUserCommand(appUser)));
    }

    /// <summary>
    /// Update user status
    /// </summary>
    /// <param name="UpdateUserStatus"></param>
    /// <returns></returns>
    [HttpPut("status")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateUserStatus UpdateUserStatus)
    {
        var existingUser = await sender.Send(new GetAppUserByIdQuery(UpdateUserStatus.UserId));

        if (existingUser == null)
            throw new KeyNotFoundException("User not found.");
        existingUser.IsActive = UpdateUserStatus.IsActive;

        return Ok(await sender.Send(new UpdateAppUserCommand(existingUser)));
    }

    #endregion POST & PUT

    #region DELETE

    /// <summary>
    /// Delete user
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await sender.Send(new DeleteAppUserCommand(id)));
    }

    #endregion DELETE
}