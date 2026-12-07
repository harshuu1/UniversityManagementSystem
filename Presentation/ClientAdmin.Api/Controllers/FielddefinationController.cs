using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.FieldDefinition.Queries.FieldDefinitionQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class FieldDefinationController(ISender sender) : ControllerBase
    {

        #region Member Variables

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets Field Names by Table.
        /// </summary>
        /// <param name="tableId">The table ID to fetch its fields.</param>

        [HttpGet("tables/fields/{tableId}")]
        public async Task<IActionResult> GetFieldNamesByTableId(int tableId)
        {
            var fields = await _sender.Send(new GetFieldsByTableQuery(tableId));
            return Ok(fields);
        }

        #endregion

    }
}
