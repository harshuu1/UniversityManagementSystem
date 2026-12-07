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
using Entities.Models.ResearchPublication;
using BusinessRule.ResearchPublication;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ResearchPublication.Queries;
using Application.Modules.ResearchPublication.Commands;
using DTOs.ResearchPublication;
using DTOs.ResearchPublication.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ResearchPublication operations
    /// </summary>
    [Route("researchpublications")]
    [ApiController]
    public class ResearchPublicationController(IResearchPublication context, ResearchPublicationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IResearchPublication _context = context;
        private readonly ResearchPublicationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ResearchPublication records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllResearchPublicationsQuery()));
        }

        /// <summary>
        /// Gets ResearchPublication by ID
        /// </summary>
        /// <param name="id">The ID of the ResearchPublication to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetResearchPublicationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetResearchPublicationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific researchpublication by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetResearchPublicationReferences(Int32 id)
        {
          var references = (await _context.GetResearchPublicationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ResearchPublication data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetResearchPublication([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetResearchPublicationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ResearchPublicationListProfile data
        /// </summary>
        [HttpPost("researchpublicationlistprofile")]
        public async Task<IActionResult> GetResearchPublicationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetResearchPublicationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ResearchPublication
        /// </summary>
        [HttpPost("/researchpublication")]
        public async Task<IActionResult> CreateResearchPublication([FromBody] ResearchPublicationModel researchpublication)
        {
            return Ok(await _mediator.Send(new CreateResearchPublicationCommand(researchpublication)));
        }

        /// <summary>
        /// Updates a ResearchPublication
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateResearchPublication([FromBody] ResearchPublicationModel researchpublication)
        {
            return Ok(await _mediator.Send(new UpdateResearchPublicationCommand(researchpublication)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ResearchPublication by ID
        /// </summary>
        /// <param name="id">ResearchPublication ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteResearchPublicationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ResearchPublication for ResearchPublicationForm form
        /// </summary>
        [HttpPost("/forms/researchpublicationform")]
        public async Task<CreationResponseModel<Int32>> CreateResearchPublicationForm([FromBody] ResearchPublicationCardViewProfileDTO researchpublication)
        {

            return await _mediator.Send(new CreateResearchPublicationFormCommand(researchpublication));
        }

        /// <summary>
        /// Updates ResearchPublication for ResearchPublicationForm form
        /// </summary>
        [HttpPut("/forms/researchpublicationform")]
        public async Task<CreationResponseModel<Int32>> UpdateResearchPublicationForm([FromBody] ResearchPublicationCardViewProfileDTO researchpublication)
        {

            return await _mediator.Send(new UpdateResearchPublicationFormCommand(researchpublication));
        }

        #endregion


    }
}
