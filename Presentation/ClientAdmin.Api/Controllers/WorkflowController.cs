using System.Threading.Tasks;
using Entities.Models.Workflow;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Workflow.Commands.WorkflowCommands;
using static Application.Modules.Workflow.Queries.WorkflowQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("workflow")]
    [ApiController]
    public class WorkflowController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        [HttpGet("by-form/{formId}")]
        public async Task<IActionResult> GetByForm(int formId, [FromQuery] string? tableName = null)
        {
            var result = await _sender.Send(new GetWorkflowByFormQuery(formId, tableName));
            return Ok(result);
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetRecordStatus([FromQuery] int formId, [FromQuery] string tableName, [FromQuery] string recordId)
        {
            var result = await _sender.Send(new GetWorkflowRecordStatusQuery(formId, tableName, recordId));
            return Ok(result);
        }

        [HttpPost("statuses")]
        public async Task<IActionResult> GetBatchStatuses([FromBody] WorkflowBatchStatusRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request.");

            var result = await _sender.Send(new GetWorkflowBatchStatusesQuery(request.FormId, request.TableName, request.RecordIds));
            return Ok(result);
        }

        [HttpPost("transition")]
        public async Task<IActionResult> ExecuteTransition([FromBody] ExecuteWorkflowTransitionRequest request)
        {
            if (request == null)
                return BadRequest("Invalid transition request.");

            var result = await _sender.Send(new ExecuteWorkflowTransitionCommand(request));
            return Ok(result);
        }

        [HttpGet("pending-approvals")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            var result = await _sender.Send(new GetPendingApprovalsQuery());
            return Ok(result);
        }
    }
}
