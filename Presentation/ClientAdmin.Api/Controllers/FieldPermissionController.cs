using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("field-permissions")]
    [ApiController]
    public class FieldPermissionController(IFieldPermission fieldPermission) : ControllerBase
    {
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentUserFieldPermissions([FromQuery] string tableName, [FromQuery] int? formId = null)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                return Ok(new { });

            var permissions = await _fieldPermission.GetFieldPermissionsForCurrentUserAsync(tableName, formId);
            return Ok(permissions);
        }
    }
}
