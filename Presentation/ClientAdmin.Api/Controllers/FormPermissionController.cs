using DTOs.FormPermission;
using Entities.Models.FormPermission;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.FormPermission.Commands.FormPermissionCommands;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("form-permissions")]
    [ApiController]
    public class FormPermissionController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets Form Permissions by Role ID.
        /// </summary>
        /// <param name="roleId">The unique ID of the Role.</param>
        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetById(int roleId)
        {
            return Ok(await _sender.Send(new GetFormPermissionByRoleIdQuery(roleId)));
        }

        /// <summary>
        /// Gets Form Permission by Role and Form ID.
        /// </summary>
        /// <param name="roleId">The unique ID of the Role.</param>
        /// <param name="formId">The unique ID of the Form.</param>
        [HttpGet("{roleId}/{formId}")]
        public async Task<IActionResult> GetByFormId(int roleId, int formId)
        {
            return Ok(await _sender.Send(new GetFormPermissionByRoleAndFormQuery(roleId, formId)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Get All Forms.
        /// </summary>
        [HttpGet()] // CHANGED FROM HttpPost TO HttpGet
        public async Task<IActionResult> GetAllForm()
        {
            return Ok(await _sender.Send(new GetAllFormsQuery()));
        }

        /// <summary>
        /// Creates a new Form Permission.
        /// </summary>
        [HttpPost("/form-permission")]
        public async Task<IActionResult> Create([FromBody] FormPermissionDto permission)
        {
            return Ok(await _sender.Send(new CreateFormPermissionCommand(permission)));
        }




        /// <summary>
        /// Updates a Form Permission.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] FormPermissionDto permission)
        {
            return Ok(await _sender.Send(new UpdateFormPermissionCommand(permission)));
        }



        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a Form Permission by Form ID and Role ID.
        /// </summary>
       [HttpDelete("{formId}/{roleId}")]
        public async Task<IActionResult> Delete([FromRoute] int formId, [FromRoute] int roleId)
        {
            var result = await _sender.Send(new DeleteFormPermissionCommand(formId, roleId));
            return Ok(result);
        }


        #endregion

    }
}





