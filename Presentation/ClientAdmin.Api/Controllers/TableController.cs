using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.TableDefination.Queries.TableDefinationQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("tables")]
    [ApiController]
    public class TableController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Retrieves a list of all tables available in the system.
        /// </summary>
        /// <returns>List of table metadata.</returns>
        [AllowAnonymous]
        [HttpGet()]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetTablesQuery()));
        }

        /// <summary>
        /// Retrieves all fields/columns for a given table name.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <returns>List of fields in the specified table.</returns>
        [HttpGet("{tableName}/fields")]
        public async Task<IActionResult> GetAllFieldsOfTable(string tableName)
        {
            return Ok(await _sender.Send(new GetFieldsOfTableByNameQuery(tableName)));
        }


        #endregion
    }
}