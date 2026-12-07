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
using Entities.Models.GrievanceTicket;
using BusinessRule.GrievanceTicket;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.GrievanceTicket.Queries;
using Application.Modules.GrievanceTicket.Commands;
using DTOs.GrievanceTicket;
using DTOs.GrievanceTicket.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing GrievanceTicket operations
    /// </summary>
    [Route("grievancetickets")]
    [ApiController]
    public class GrievanceTicketController(IGrievanceTicket context, GrievanceTicketRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IGrievanceTicket _context = context;
        private readonly GrievanceTicketRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all GrievanceTicket records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllGrievanceTicketsQuery()));
        }

        /// <summary>
        /// Gets GrievanceTicket by ID
        /// </summary>
        /// <param name="id">The ID of the GrievanceTicket to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGrievanceTicketById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetGrievanceTicketByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific grievanceticket by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetGrievanceTicketReferences(Int32 id)
        {
          var references = (await _context.GetGrievanceTicketReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered GrievanceTicket data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetGrievanceTicket([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetGrievanceTicketQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered GrievanceTicketListProfile data
        /// </summary>
        [HttpPost("grievanceticketlistprofile")]
        public async Task<IActionResult> GetGrievanceTicketListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetGrievanceTicketListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new GrievanceTicket
        /// </summary>
        [HttpPost("/grievanceticket")]
        public async Task<IActionResult> CreateGrievanceTicket([FromBody] GrievanceTicketModel grievanceticket)
        {
            return Ok(await _mediator.Send(new CreateGrievanceTicketCommand(grievanceticket)));
        }

        /// <summary>
        /// Updates a GrievanceTicket
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateGrievanceTicket([FromBody] GrievanceTicketModel grievanceticket)
        {
            return Ok(await _mediator.Send(new UpdateGrievanceTicketCommand(grievanceticket)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a GrievanceTicket by ID
        /// </summary>
        /// <param name="id">GrievanceTicket ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteGrievanceTicketCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates GrievanceTicket for GrievanceTicketForm form
        /// </summary>
        [HttpPost("/forms/grievanceticketform")]
        public async Task<CreationResponseModel<Int32>> CreateGrievanceTicketForm([FromBody] GrievanceTicketCardViewProfileDTO grievanceticket)
        {

            return await _mediator.Send(new CreateGrievanceTicketFormCommand(grievanceticket));
        }

        /// <summary>
        /// Updates GrievanceTicket for GrievanceTicketForm form
        /// </summary>
        [HttpPut("/forms/grievanceticketform")]
        public async Task<CreationResponseModel<Int32>> UpdateGrievanceTicketForm([FromBody] GrievanceTicketCardViewProfileDTO grievanceticket)
        {

            return await _mediator.Send(new UpdateGrievanceTicketFormCommand(grievanceticket));
        }

        #endregion


    }
}
