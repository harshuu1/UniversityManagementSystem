using DTOs.Kpi;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Kpi.Commands.KpiCommands;
using static Application.Modules.Kpi.Queries.KpiQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("kpi")]
    [ApiController]
    public class KpiController(IMediator Sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly IMediator _sender = Sender;
        #endregion

        #region GET

        /// <summary>
        /// Gets All Kpi.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllKpisQuery()));
        }

        /// <summary>
        /// Gets Kpi by ID.
        /// </summary>
        /// <param name="id">The unique ID of the Kpi.</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok( await _sender.Send(new GetKpiByIdQuery(id)));           
        }

        /// <summary>
        /// Gets Kpi Usage by kpiId.
        /// </summary>
        /// <param name="kpiId">The Gets Kpi Usage.</param>
        [HttpGet("/kpi/usage/{kpiId}")]
        public async Task<IActionResult> GetUsage(int kpiId)
        {
            return Ok(await _sender.Send(new GetKpiUsageQuery(kpiId)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Creates a new Kpi.
        /// </summary>
        [HttpPost]
        public async Task<int> Create([FromBody] KpiDto kpi)
        {
            return await _sender.Send(new CreateKpiCommand(kpi));
        }

        /// <summary>
        /// Gets All Kpi Server Side Pagination.
        /// </summary>
        [HttpPost("/kpis")]
        public async Task<IActionResult> Get(Request request)
        {
            return Ok((await _sender.Send(new GetKpisQuery(request))).ToResult());
        }

        /// <summary>
        /// Updates a new Kpi.
        /// </summary>
        [HttpPut]
        public async Task<bool> Update([FromBody] KpiDto kpi)
        {
            return await _sender.Send(new UpdateKpiCommand(kpi));
        }


        #endregion

        #region DELETE

        /// <summary>
        /// Deletes an Kpi by ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteKpiCommand(id));
        }

        #endregion

    }
}