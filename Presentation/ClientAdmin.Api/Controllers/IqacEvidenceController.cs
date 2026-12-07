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
using Entities.Models.IqacEvidence;
using BusinessRule.IqacEvidence;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.IqacEvidence.Queries;
using Application.Modules.IqacEvidence.Commands;
using DTOs.IqacEvidence;
using DTOs.IqacEvidence.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing IqacEvidence operations
    /// </summary>
    [Route("iqacevidences")]
    [ApiController]
    public class IqacEvidenceController(IIqacEvidence context, IqacEvidenceRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IIqacEvidence _context = context;
        private readonly IqacEvidenceRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all IqacEvidence records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllIqacEvidencesQuery()));
        }

        /// <summary>
        /// Gets IqacEvidence by ID
        /// </summary>
        /// <param name="id">The ID of the IqacEvidence to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIqacEvidenceById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetIqacEvidenceByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific iqacevidence by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetIqacEvidenceReferences(Int32 id)
        {
          var references = (await _context.GetIqacEvidenceReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered IqacEvidence data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetIqacEvidence([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIqacEvidenceQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered IqacEvidenceListProfile data
        /// </summary>
        [HttpPost("iqacevidencelistprofile")]
        public async Task<IActionResult> GetIqacEvidenceListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIqacEvidenceListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new IqacEvidence
        /// </summary>
        [HttpPost("/iqacevidence")]
        public async Task<IActionResult> CreateIqacEvidence([FromBody] IqacEvidenceModel iqacevidence)
        {
            return Ok(await _mediator.Send(new CreateIqacEvidenceCommand(iqacevidence)));
        }

        /// <summary>
        /// Updates a IqacEvidence
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateIqacEvidence([FromBody] IqacEvidenceModel iqacevidence)
        {
            return Ok(await _mediator.Send(new UpdateIqacEvidenceCommand(iqacevidence)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a IqacEvidence by ID
        /// </summary>
        /// <param name="id">IqacEvidence ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteIqacEvidenceCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("department/by-plantid/{id}")]
        public async Task<IActionResult> GetDepartmentByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetDepartmentByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates IqacEvidence for IqacEvidenceForm form
        /// </summary>
        [HttpPost("/forms/iqacevidenceform")]
        public async Task<CreationResponseModel<Int32>> CreateIqacEvidenceForm([FromBody] IqacEvidenceCardViewProfileDTO iqacevidence)
        {

            return await _mediator.Send(new CreateIqacEvidenceFormCommand(iqacevidence));
        }

        /// <summary>
        /// Updates IqacEvidence for IqacEvidenceForm form
        /// </summary>
        [HttpPut("/forms/iqacevidenceform")]
        public async Task<CreationResponseModel<Int32>> UpdateIqacEvidenceForm([FromBody] IqacEvidenceCardViewProfileDTO iqacevidence)
        {

            return await _mediator.Send(new UpdateIqacEvidenceFormCommand(iqacevidence));
        }

        #endregion


    }
}
