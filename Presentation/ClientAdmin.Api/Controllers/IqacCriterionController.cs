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
using Entities.Models.IqacCriterion;
using BusinessRule.IqacCriterion;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.IqacCriterion.Queries;
using Application.Modules.IqacCriterion.Commands;
using DTOs.IqacCriterion;
using DTOs.IqacCriterion.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing IqacCriterion operations
    /// </summary>
    [Route("iqaccriterions")]
    [ApiController]
    public class IqacCriterionController(IIqacCriterion context, IqacCriterionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IIqacCriterion _context = context;
        private readonly IqacCriterionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all IqacCriterion records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllIqacCriterionsQuery()));
        }

        /// <summary>
        /// Gets IqacCriterion by ID
        /// </summary>
        /// <param name="id">The ID of the IqacCriterion to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIqacCriterionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetIqacCriterionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific iqaccriterion by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetIqacCriterionReferences(Int32 id)
        {
          var references = (await _context.GetIqacCriterionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered IqacCriterion data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetIqacCriterion([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIqacCriterionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered IqacCriterionListProfile data
        /// </summary>
        [HttpPost("iqaccriterionlistprofile")]
        public async Task<IActionResult> GetIqacCriterionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIqacCriterionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new IqacCriterion
        /// </summary>
        [HttpPost("/iqaccriterion")]
        public async Task<IActionResult> CreateIqacCriterion([FromBody] IqacCriterionModel iqaccriterion)
        {
            return Ok(await _mediator.Send(new CreateIqacCriterionCommand(iqaccriterion)));
        }

        /// <summary>
        /// Updates a IqacCriterion
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateIqacCriterion([FromBody] IqacCriterionModel iqaccriterion)
        {
            return Ok(await _mediator.Send(new UpdateIqacCriterionCommand(iqaccriterion)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a IqacCriterion by ID
        /// </summary>
        /// <param name="id">IqacCriterion ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteIqacCriterionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates IqacCriterion for IqacCriterionForm form
        /// </summary>
        [HttpPost("/forms/iqaccriterionform")]
        public async Task<CreationResponseModel<Int32>> CreateIqacCriterionForm([FromBody] IqacCriterionCardViewProfileDTO iqaccriterion)
        {

            return await _mediator.Send(new CreateIqacCriterionFormCommand(iqaccriterion));
        }

        /// <summary>
        /// Updates IqacCriterion for IqacCriterionForm form
        /// </summary>
        [HttpPut("/forms/iqaccriterionform")]
        public async Task<CreationResponseModel<Int32>> UpdateIqacCriterionForm([FromBody] IqacCriterionCardViewProfileDTO iqaccriterion)
        {

            return await _mediator.Send(new UpdateIqacCriterionFormCommand(iqaccriterion));
        }

        #endregion


    }
}
