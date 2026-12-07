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
using Entities.Models.FeeHead;
using BusinessRule.FeeHead;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FeeHead.Queries;
using Application.Modules.FeeHead.Commands;
using DTOs.FeeHead;
using DTOs.FeeHead.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FeeHead operations
    /// </summary>
    [Route("feeheads")]
    [ApiController]
    public class FeeHeadController(IFeeHead context, FeeHeadRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFeeHead _context = context;
        private readonly FeeHeadRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FeeHead records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFeeHeadsQuery()));
        }

        /// <summary>
        /// Gets FeeHead by ID
        /// </summary>
        /// <param name="id">The ID of the FeeHead to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeHeadById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFeeHeadByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific feehead by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFeeHeadReferences(Int32 id)
        {
          var references = (await _context.GetFeeHeadReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FeeHead data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFeeHead([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeHeadQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FeeHeadListProfile data
        /// </summary>
        [HttpPost("feeheadlistprofile")]
        public async Task<IActionResult> GetFeeHeadListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeHeadListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FeeHead
        /// </summary>
        [HttpPost("/feehead")]
        public async Task<IActionResult> CreateFeeHead([FromBody] FeeHeadModel feehead)
        {
            return Ok(await _mediator.Send(new CreateFeeHeadCommand(feehead)));
        }

        /// <summary>
        /// Updates a FeeHead
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFeeHead([FromBody] FeeHeadModel feehead)
        {
            return Ok(await _mediator.Send(new UpdateFeeHeadCommand(feehead)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FeeHead by ID
        /// </summary>
        /// <param name="id">FeeHead ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFeeHeadCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FeeHead for FeeHeadForm form
        /// </summary>
        [HttpPost("/forms/feeheadform")]
        public async Task<CreationResponseModel<Int32>> CreateFeeHeadForm([FromBody] FeeHeadCardViewProfileDTO feehead)
        {

            return await _mediator.Send(new CreateFeeHeadFormCommand(feehead));
        }

        /// <summary>
        /// Updates FeeHead for FeeHeadForm form
        /// </summary>
        [HttpPut("/forms/feeheadform")]
        public async Task<CreationResponseModel<Int32>> UpdateFeeHeadForm([FromBody] FeeHeadCardViewProfileDTO feehead)
        {

            return await _mediator.Send(new UpdateFeeHeadFormCommand(feehead));
        }

        #endregion


    }
}
