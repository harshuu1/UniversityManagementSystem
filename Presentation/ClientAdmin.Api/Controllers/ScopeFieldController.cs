using DTOs.ScopeFields;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ScopeField.Commands.ScopeFieldCommand;
using static Application.Modules.ScopeField.Queries.ScopeFieldQueries;

namespace ClientAdmin.Api.Controllers
{

    [Route("ScopeFields")]
    [ApiController]
    public class ScopeFieldController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISender _sender = sender;

        #endregion

        #region GET


        ///<summary>
        ///Retrieves all Scope Tables.
        ///</summary> 

        [HttpGet("lookup-tables")]
        public async Task<IActionResult> GetAllIsLookupTable()
        {
            return Ok(await _sender.Send(new GetScopeTablesQuery()));
        }
        ///<summary>
        ///Retrieves configured(scoped) fields for a specific table.
        ///</summary> 
        [HttpGet("{tableId}/scoped-data")]
        public async Task<IActionResult> GetScopedTableData(int tableId)
        {
            return Ok(await _sender.Send(new GetScopedTableDataQuery(tableId)));
        }

        ///<summary>
        ///Retrieves a user’s saved scope configuration, including selected field values per table.d
        ///</summary> 
        [HttpGet("saved-scope/{userId}")]
        public async Task<IActionResult> GetSavedScope(int userId)
        {

            return Ok(await _sender.Send(new GetSaveScopeFieldDataQuery(userId)));
        }

        #endregion  


        #region POST

        ///<summary>
        ///Saves or updates a user’s scope configuration by storing selected field values for a specific table.
        ///</summary> 
        [HttpPost("save-scope")]
        public async Task<IActionResult> SaveScope([FromBody] List<ScopeFieldSaveDTO> scopes)
        {
            return Ok(await _sender.Send(new SaveScopeCommand(scopes)));
        }

        #endregion


    }
}
