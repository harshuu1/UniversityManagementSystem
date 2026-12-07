using System.Threading;
using System.Threading.Tasks;
using Entities.Models.ThermalPrint;
using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("thermal-print")]
    [ApiController]
    public class ThermalPrintController(IRawSocketPrinterService printerService) : ControllerBase
    {
        private readonly IRawSocketPrinterService _printerService = printerService;

        [HttpGet("printers")]
        public async Task<IActionResult> GetPrinters()
        {
            return Ok(await _printerService.GetPrintersAsync());
        }

        [HttpPost("printers")]
        public async Task<IActionResult> SavePrinter([FromBody] ThermalPrinterConfigModel printer)
        {
            var saved = await _printerService.SavePrinterAsync(printer);
            return Ok(saved);
        }

        [HttpDelete("printers/{id:int}")]
        public async Task<IActionResult> DeletePrinter(int id)
        {
            var deleted = await _printerService.DeletePrinterAsync(id);
            return Ok(new { deleted });
        }

        [HttpPost("preview-zpl")]
        public async Task<IActionResult> PreviewZpl([FromBody] ThermalPrintRequest request)
        {
            var result = await _printerService.PreviewZplAsync(request);
            return Ok(result);
        }

        [HttpPost("print")]
        public async Task<IActionResult> Print([FromBody] ThermalPrintRequest request, CancellationToken cancellationToken)
        {
            var result = await _printerService.PrintLabelsAsync(request, cancellationToken);
            return Ok(result);
        }
    }
}
