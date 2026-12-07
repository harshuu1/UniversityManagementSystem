using DTOs.ReportCategory;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;
using static Application.Modules.ReportCategory.Queries.ReportCategoryQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("report-categories")]
    public class ReportCategoryController(IMediator _sender) : ControllerBase
    {
    
        #region GET 

        /// <summary>
        /// Retrieves parent report categories, optionally excluding the current category.
        /// </summary>
        [HttpGet("/parent-categories")]
        public async Task<IActionResult> GetParentCategories([FromQuery] int? currentId)
        {
            return Ok(await _sender.Send(new GetParentCategoriesQuery(currentId)));
        }
        /// <summary>
        /// Gets ReportCategory by ID.
        /// </summary>
        /// <param name="id">The unique ID of the ReportCategory.</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportCategoryById(int id)
        {
            var result = await _sender.Send(new GetReportCategoryByIdQuery(id));
        
            return Ok(result);
        }
        /// <summary>
        /// Get all ReportCategories.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllReportCategories()
        {
            return Ok(await _sender.Send(new GetAllReportCategoriesQuery()));
        }
        /// <summary>
        /// Get usage details for a specific report category.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCategoryUsage(int id)
        {
            return Ok(await _sender.Send(new GetCategoryUsageQuery(id)));
        }

        #endregion

        #region POST & PUT 
        /// <summary>
        /// Creates a new ReportCategory.
        /// </summary>
        [HttpPost("/report-category")]
        public async Task<IActionResult> CreateReportCategory([FromBody] ReportCategoryDto report)
        {
            return Ok(await _sender.Send(new CreateReportCategoryCommand(report)));
        }
        /// <summary>
        /// Get All ReportCategories Server Side Pagination.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetReportCategories([FromBody] Request request)
        {
            var result = await _sender.Send(new GetReportCategoriesQuery(request));
            return Ok(result);
        }
        /// <summary>
        /// Updates an ReportCategory by ID.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateReportCategory([FromBody] ReportCategoryDto report)
        {
            return Ok(await _sender.Send(new UpdateReportCategoryCommand(report)));
        }

        #endregion

        #region DELETE 
        /// <summary>
        /// Deletes an ReportCategory by ID.
        /// </summary>
        /// <param name="id">The unique ID of the ReportCategory to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportCategory(int id)
        {
            return Ok(await _sender.Send(new DeleteReportCategoryCommand(id)));
        }

        #endregion


    }
}
