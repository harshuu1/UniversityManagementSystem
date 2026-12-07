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
using Entities.Models.FeeStructure;
using BusinessRule.FeeStructure;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FeeStructure.Queries;
using Application.Modules.FeeStructure.Commands;
using DTOs.FeeStructure;
using DTOs.FeeStructure.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FeeStructure operations
    /// </summary>
    [Route("feestructures")]
    [ApiController]
    public class FeeStructureController(IFeeStructure context, FeeStructureRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFeeStructure _context = context;
        private readonly FeeStructureRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FeeStructure records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFeeStructuresQuery()));
        }

        /// <summary>
        /// Gets FeeStructure by ID
        /// </summary>
        /// <param name="id">The ID of the FeeStructure to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeStructureById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFeeStructureByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific feestructure by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFeeStructureReferences(Int32 id)
        {
          var references = (await _context.GetFeeStructureReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FeeStructure data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFeeStructure([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeStructureQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FeeStructureListProfile data
        /// </summary>
        [HttpPost("feestructurelistprofile")]
        public async Task<IActionResult> GetFeeStructureListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFeeStructureListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FeeStructure
        /// </summary>
        [HttpPost("/feestructure")]
        public async Task<IActionResult> CreateFeeStructure([FromBody] FeeStructureModel feestructure)
        {
            return Ok(await _mediator.Send(new CreateFeeStructureCommand(feestructure)));
        }

        /// <summary>
        /// Updates a FeeStructure
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFeeStructure([FromBody] FeeStructureModel feestructure)
        {
            return Ok(await _mediator.Send(new UpdateFeeStructureCommand(feestructure)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FeeStructure by ID
        /// </summary>
        /// <param name="id">FeeStructure ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFeeStructureCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FeeStructure for FeeStructureForm form
        /// </summary>
        [HttpPost("/forms/feestructureform")]
        public async Task<CreationResponseModel<Int32>> CreateFeeStructureForm([FromBody] FeeStructureCardViewProfileDTO feestructure)
        {

            return await _mediator.Send(new CreateFeeStructureFormCommand(feestructure));
        }

        /// <summary>
        /// Updates FeeStructure for FeeStructureForm form
        /// </summary>
        [HttpPut("/forms/feestructureform")]
        public async Task<CreationResponseModel<Int32>> UpdateFeeStructureForm([FromBody] FeeStructureCardViewProfileDTO feestructure)
        {

            return await _mediator.Send(new UpdateFeeStructureFormCommand(feestructure));
        }

        #endregion


    }
}
