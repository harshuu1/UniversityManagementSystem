using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.DynamicMenu.Queries.DynamicMenuQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("dynamic-menu")]
    [ApiController]
    public class DynamicMenuController(ISender sender) : ControllerBase
    {
        #region Member Variables

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets all menu items for the logged-in user's role.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllMenu()
        {
            //var roleId = int.TryParse(User.FindFirst("roleId")?.Value, out var id) ? id : 0;
            return Ok(await _sender.Send(new GetMenuQuery()));
        }

        /// <summary>
        /// Retrieves form-level permissions for the logged-in user's role.
        /// </summary>
        [HttpGet("permissions")]
        public async Task<IActionResult> GetFormPermissionByRoleId()
        {
            return Ok(await _sender.Send(new GetFormPermissionsQuery()));
        }

        /// <summary>
        /// Retrieves redirect/page navigation permissions for the logged-in user's role.
        /// </summary>
        [HttpGet("path-permissions")]
        public async Task<IActionResult> GetRedirectPermissionByRoleId()
        {
            return Ok(await _sender.Send(new GetRedirectPermissionsQuery()));
        }


        #endregion
    }
}
