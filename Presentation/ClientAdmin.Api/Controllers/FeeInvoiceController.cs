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
using Entities.Models.FeeInvoice;
using BusinessRule.FeeInvoice;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FeeInvoice.Queries;
using Application.Modules.FeeInvoice.Commands;
using DTOs.FeeInvoice;
using DTOs.FeeInvoice.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FeeInvoice operations
    /// </summary>
    [Route("feeinvoices")]
    [ApiController]
    public class FeeInvoiceController(IFeeInvoice context, FeeInvoiceRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFeeInvoice _context = context;
        private readonly FeeInvoiceRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FeeInvoice records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFeeInvoicesQuery()));
        }

        /// <summary>
        /// Gets FeeInvoice by ID
        /// </summary>
        /// <param name="id">The ID of the FeeInvoice to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeInvoiceById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific feeinvoice by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFeeInvoiceReferences(Int32 id)
        {
          var references = (await _context.GetFeeInvoiceReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FeeInvoice data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFeeInvoice([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FeeInvoiceListProfile data
        /// </summary>
        [HttpPost("feeinvoicelistprofile")]
        public async Task<IActionResult> GetFeeInvoiceListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeInvoiceListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FeeInvoice
        /// </summary>
        [HttpPost("/feeinvoice")]
        public async Task<IActionResult> CreateFeeInvoice([FromBody] FeeInvoiceModel feeinvoice)
        {
            return Ok(await _mediator.Send(new CreateFeeInvoiceCommand(feeinvoice)));
        }

        /// <summary>
        /// Updates a FeeInvoice
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFeeInvoice([FromBody] FeeInvoiceModel feeinvoice)
        {
            return Ok(await _mediator.Send(new UpdateFeeInvoiceCommand(feeinvoice)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FeeInvoice by ID
        /// </summary>
        /// <param name="id">FeeInvoice ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFeeInvoiceCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FeeInvoice for FeeInvoiceForm form
        /// </summary>
        [HttpPost("/forms/feeinvoiceform")]
        public async Task<CreationResponseModel<Int32>> CreateFeeInvoiceForm([FromBody] FeeInvoiceCardViewProfileDTO feeinvoice)
        {

            return await _mediator.Send(new CreateFeeInvoiceFormCommand(feeinvoice));
        }

        /// <summary>
        /// Updates FeeInvoice for FeeInvoiceForm form
        /// </summary>
        [HttpPut("/forms/feeinvoiceform")]
        public async Task<CreationResponseModel<Int32>> UpdateFeeInvoiceForm([FromBody] FeeInvoiceCardViewProfileDTO feeinvoice)
        {

            return await _mediator.Send(new UpdateFeeInvoiceFormCommand(feeinvoice));
        }

        #endregion


    }
}
