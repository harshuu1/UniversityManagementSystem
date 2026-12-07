using DTOs.PredefindQuery;
using Entities.Models.PredefinedQuery;
using Entities.Models.Request;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace ClientAdmin.Api.Controllers
{
    [Route("/predefined-queries")]
    [ApiController]
    [Authorize]
    
    public class PredefinedQueryController(ISender sender, IPredefinedQueryRepository repository) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly IPredefinedQueryRepository _repository = repository;
        private readonly ISender _sender = sender;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Detail queries.
        /// </summary>

        [HttpGet("GetDetailQuery")]
        public async Task<IActionResult> GetReportingDetailQueryOptions(
            [FromQuery] int currentQueryId

        )
        {
            var result = await _sender.Send(
                new GetReportingDetailQueryQuery(
                    currentQueryId
                )
            );

            return Ok(result);
        }


        /// <summary>
        /// Retrieves all predefined queries.
        /// Optionally filters by QueryTypeId.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll(int? queryTypeId = null)
        {
            return Ok(await _sender.Send(new GetAllPredefinedQueries(queryTypeId)));
        }

        /// <summary>
        /// Retrieves a predefined query by its ID.
        /// </summary>

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetPredefinedQueryById(id)));
        }



        /// <summary>
        /// Retrieves all available field types used in predefined query parameters.
        /// </summary>
        /// 

        [HttpGet("field-types")]
        public async Task<IActionResult> GetFieldTypes()
        {
            return Ok(await _sender.Send(new GetFieldTypesQuery()));
            
        }


        /// <summary>
        /// Retrieves all predefined queries with support for filtering, paging, and sorting.
        /// </summary>
        /// 
        [HttpPost]
        public async Task<IActionResult> GetAllPredefinedQuery(Request request)
        {
            return Ok(await _sender.Send(new GetAllPredefinedQuery(request)));
        }
        /// <summary>
        /// Retrieves all child query 
        /// </summary>
        /// 
        [HttpPost("{parentId}/children/paged")]
        public async Task<IActionResult> GetPredefinedQueryChildrenPaged(int parentId)
        { return Ok(await _sender.Send(new GetPredefinedQueryChildrenPagedQuery(parentId))); }

        /// <summary>
        /// Retrieves usage details of a PDF report configuration bound to a predefined query.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPdfReportConfigurationUsage(int id)
        {
            return Ok(await _sender.Send(new GetPdfReportConfigurationUsageQuery(id)));
        }

        /// <summary>
        /// Returns external usage information for a Detail query.
        /// </summary>
        [HttpGet("{detailId}/detail-usage-check")]
        public async Task<IActionResult> GetDetailQueryExternalUsages(int detailId)
        {
            if (detailId <= 0)
                return Ok(new PredefinedQueryUsageDtoModel());

            var result = await _repository.GetDetailQueryExternalUsagesAsync(detailId);
            return Ok(result);
        }

        [HttpGet("/predefined-queries/pdf-report-configurations")]
        [Authorize]
        public async Task<IActionResult> GetPredefinedQueriesForDropdown()
        {
            return Ok(await _sender.Send(new GetPredefinedQueriesForDropdownQuery()));
        }


        /// <summary>
        /// Executes a predefined query and exports the result to an Excel file.
        /// </summary>


        [HttpGet("exports")]
        public async Task<IActionResult> ExecuteAndExport(
            int Exid,
            int pageOffset = 1,
            int pageSize = 10,
            [FromQuery] Dictionary<string, string>? parameters = null)
        {
            var response = await _sender.Send(
                new GetExecuteAndExportQuery(Exid, pageOffset, pageSize, parameters)
            );

            return File(
                response.FileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                response.FileName
            );
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new predefined query along with its metadata and parameters.
        /// Uses MediatR command for domain-driven execution.
        /// </summary>
        
        [HttpPost("/predefined-query")]
        public async Task<IActionResult> Create([FromBody] PredefinedQueryDto Model)
        {
            return Ok(await _sender.Send(new CreatePredefinedQueryCommand(Model)));
        }



        /// <summary>
        /// Updates an existing predefined query.  
        /// Validates ID matching and uses MediatR command for update execution.
        /// </summary>

        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] PredefinedQueryDto Model)
        {
            bool isSuccess = await _sender.Send(new UpdateDynamicPredefinedQueryCommand(Model));
            return Ok(isSuccess);
        }

        #endregion

        #region DELETE

        /// <summary>
        /// Deletes a predefined query by its ID.
        /// </summary>

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _sender.Send(new DeletePredefinedQueryCommand(id)));
        }

        #endregion

        #region Execute

        /// <summary>
        /// Executes a predefined query in test mode without saving.
        /// Useful for validating dynamic SQL and parameters.
        /// </summary>
        /// 
        [HttpPost("{id}/test")]
        public async Task<IActionResult> ExecuteTest(int id, [FromBody] QueryExecutionRequestModel request)
        {
            return Ok(await _sender.Send(new ExecuteTestQuery(id, request)));
        }

        #endregion
    }
}
