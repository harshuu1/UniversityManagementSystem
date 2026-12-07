using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.FeeInvoiceLine;
using BusinessRule.FeeInvoiceLine;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FeeInvoiceLine.Queries;
using Application.Modules.FeeInvoiceLine.Commands;
using DTOs.FeeInvoiceLine;
using DTOs.FeeInvoiceLine.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FeeInvoiceLine operations
    /// </summary>
    [Route("feeinvoicelines")]
    [ApiController]
    public class FeeInvoiceLineController(IFeeInvoiceLine context, FeeInvoiceLineRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFeeInvoiceLine _context = context;
        private readonly FeeInvoiceLineRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FeeInvoiceLine records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFeeInvoiceLinesQuery()));
        }

        /// <summary>
        /// Gets FeeInvoiceLine by ID
        /// </summary>
        /// <param name="id">The ID of the FeeInvoiceLine to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeInvoiceLineById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceLineByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific feeinvoiceline by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFeeInvoiceLineReferences(Int32 id)
        {
          var references = (await _context.GetFeeInvoiceLineReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FeeInvoiceLine data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFeeInvoiceLine([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceLineQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FeeInvoiceLineListProfile data
        /// </summary>
        [HttpPost("feeinvoicelinelistprofile")]
        public async Task<IActionResult> GetFeeInvoiceLineListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceLineListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FeeInvoiceLine
        /// </summary>
        [HttpPost("/feeinvoiceline")]
        public async Task<IActionResult> CreateFeeInvoiceLine([FromBody] FeeInvoiceLineModel feeinvoiceline)
        {
            return Ok(await _mediator.Send(new CreateFeeInvoiceLineCommand(feeinvoiceline)));
        }

        /// <summary>
        /// Updates a FeeInvoiceLine
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFeeInvoiceLine([FromBody] FeeInvoiceLineModel feeinvoiceline)
        {
            return Ok(await _mediator.Send(new UpdateFeeInvoiceLineCommand(feeinvoiceline)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FeeInvoiceLine by ID
        /// </summary>
        /// <param name="id">FeeInvoiceLine ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFeeInvoiceLineCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FeeInvoiceLine for FeeInvoiceLineForm form
        /// </summary>
        [HttpPost("/forms/feeinvoicelineform")]
        public async Task<CreationResponseModel<Int32>> CreateFeeInvoiceLineForm([FromBody] FeeInvoiceLineCardViewProfileDTO feeinvoiceline)
        {

            return await _mediator.Send(new CreateFeeInvoiceLineFormCommand(feeinvoiceline));
        }

        /// <summary>
        /// Updates FeeInvoiceLine for FeeInvoiceLineForm form
        /// </summary>
        [HttpPut("/forms/feeinvoicelineform")]
        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoiceLineForm([FromBody] FeeInvoiceLineCardViewProfileDTO feeinvoiceline)
        {

            return await _mediator.Send(new UpdateFeeInvoiceLineFormCommand(feeinvoiceline));
        }

        #endregion


    }
}
