using Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [ApiController]
    [Route("field-types")]
    public class FieldTypesController(IFieldType repository) : ControllerBase
    {
        /// <summary>
        /// Get all fiedltype
        /// </summary>
        /// <param name="cancellationToken"></param>
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var items = await repository.GetAllAsync(cancellationToken);
            return Ok(items);
        }
    }
}