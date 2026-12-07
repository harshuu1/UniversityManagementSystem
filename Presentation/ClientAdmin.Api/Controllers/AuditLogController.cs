using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("audit-logs")]
    [ApiController]
    public class AuditLogController(IAuditLogInterceptor auditLog) : ControllerBase
    {
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        [HttpGet]
        public async Task<IActionResult> GetHistory([FromQuery] string tableName, [FromQuery] string recordId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return Ok(new object[0]);

            var history = await _auditLog.GetHistoryAsync(tableName, recordId);
            return Ok(history);
        }
    }
}
