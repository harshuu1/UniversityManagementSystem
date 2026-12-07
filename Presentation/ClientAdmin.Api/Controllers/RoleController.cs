using Application.Modules.Role.Commands;
using Application.Modules.Role.Queries;
using DTOs.Role;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("roles")]
    [ApiController]
    public class RoleController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Retrieves role details by Id.
        /// </summary>
        /// <param name="id"></param>
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetRoleByIdQuery(id)));
        }

        /// <summary>
        /// Retrieves a list of roles for dropdown selection.
        /// </summary>  
        [AllowAnonymous]
        [HttpGet("usage")]
        public async Task<IActionResult> GetRoleDropdown()
        {           
            return Ok(await _sender.Send(new GetRoleDropdownQuery()));
        }

        /// <summary>
        /// Retrieves all roles available in the system.
        /// </summary>
        [AllowAnonymous]
        [HttpGet()]
        public async Task<IActionResult> GetAllRoles()
        {            
            return Ok(await _sender.Send(new GetAllRolesQuery()));
        }

        /// <summary>
        /// Retrieves related information for a given role, including users, permissions and reports.
        /// </summary>
        /// <param name="roleId"></param>
        [HttpGet("{roleId}/permissions")]
        public async Task<IActionResult> GetRelatedRoleData(int roleId)
        {
            return Ok(await _sender.Send(new GetRelatedRoleDataQuery(roleId)));
        }

        #endregion

        #region POST & PUT 

        /// <summary> 
        /// Retrieve a list of Roles with filtering, pagination, etc.
        /// </summary>
        [HttpPost()]
        public async Task<IActionResult> GetAll([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetRolesQuery(request)));
        }
        /// <summary> 
        /// Retrieve a super admin role(usage).
        /// </summary>
        [HttpPost("{id}/usage")]
        public async Task<IActionResult> GetByIds([FromBody] List<int> ids)
        {
            return Ok(await _sender.Send(new GetRolesByIdsQuery(ids)));
        }       
        /// <summary>
        /// Create a new Role.
        /// </summary>
        [HttpPost("/role")]
        public async Task<IActionResult> Create([FromBody] RoleDTO role)
        {
            return Ok(await _sender.Send(new CreateRoleCommand(role)));
        }

        /// <summary>
        /// Update a Role by ID.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] RoleDTO role)
        {
            return Ok(await _sender.Send(new UpdateRoleCommand(role)));
        }   

        #endregion

        #region DELETE

        /// <summary>
        /// Delete a Role by ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeleteRoleCommand(id)));
        }

        #endregion

    }
}
