using DTOs.MenuPermission;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.MenuPermission.Commands.MenuPermissionCommands;
using static Application.Modules.MenuPermission.Queries.MenuPermissionQueries;

namespace ClientAdmin.Api.Controllers
{
   [Authorize]
    [Route("menu-permissions")]
    [ApiController]
    public class MenuPermissionController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Get All MenuPermission.
        /// </summary>
        /// not using this ...
        [HttpGet()]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllMenuPermissionQuery()));
        }

        /// <summary>
        /// Gets MenuPermission by roleId.
        /// </summary>
        /// <param name="roleId">The unique roleId of the MenuPermission.</param>
      
        [HttpGet("/roles/{roleId}/menu-permissions")]
        public async Task<IActionResult> GetByRoleId(int roleId)
        {
            return Ok (await _sender.Send(new GetMenuPermissionByRoleQuery(roleId)));
          
        }

        /// <summary>
        /// Gets Menu Dropdown.
        /// </summary>
        [HttpGet("menu-dropdown")]
        public async Task<IActionResult> GetMenuDropdown()
        {
            return Ok(await _sender.Send(new DynamicMenuQuery()));
        }

        #endregion

        #region POST

        /// <summary>
        /// Create, Update and Delete Menupermission.
        /// </summary>
        /// <param name="model">The unique model of the MenuPermission</param>
        /// <returns></returns>
        [HttpPost()]
        public async Task<IActionResult> AddUpdatePermissions([FromBody] UpdateMenuPermissionDto model)
        {
            return Ok(await _sender.Send( new AddUpdateMenuPermissionCommand(model)));
        }

        #endregion
    }
}
