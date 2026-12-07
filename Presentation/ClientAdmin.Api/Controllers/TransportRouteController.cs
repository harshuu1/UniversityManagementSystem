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
using Entities.Models.TransportRoute;
using BusinessRule.TransportRoute;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TransportRoute.Queries;
using Application.Modules.TransportRoute.Commands;
using DTOs.TransportRoute;
using DTOs.TransportRoute.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TransportRoute operations
    /// </summary>
    [Route("transportroutes")]
    [ApiController]
    public class TransportRouteController(ITransportRoute context, TransportRouteRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITransportRoute _context = context;
        private readonly TransportRouteRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TransportRoute records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTransportRoutesQuery()));
        }

        /// <summary>
        /// Gets TransportRoute by ID
        /// </summary>
        /// <param name="id">The ID of the TransportRoute to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransportRouteById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTransportRouteByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific transportroute by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTransportRouteReferences(Int32 id)
        {
          var references = (await _context.GetTransportRouteReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TransportRoute data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTransportRoute([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTransportRouteQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TransportRouteListProfile data
        /// </summary>
        [HttpPost("transportroutelistprofile")]
        public async Task<IActionResult> GetTransportRouteListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTransportRouteListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TransportRoute
        /// </summary>
        [HttpPost("/transportroute")]
        public async Task<IActionResult> CreateTransportRoute([FromBody] TransportRouteModel transportroute)
        {
            return Ok(await _mediator.Send(new CreateTransportRouteCommand(transportroute)));
        }

        /// <summary>
        /// Updates a TransportRoute
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTransportRoute([FromBody] TransportRouteModel transportroute)
        {
            return Ok(await _mediator.Send(new UpdateTransportRouteCommand(transportroute)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TransportRoute by ID
        /// </summary>
        /// <param name="id">TransportRoute ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTransportRouteCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TransportRoute for TransportRouteForm form
        /// </summary>
        [HttpPost("/forms/transportrouteform")]
        public async Task<CreationResponseModel<Int32>> CreateTransportRouteForm([FromBody] TransportRouteCardViewProfileDTO transportroute)
        {

            return await _mediator.Send(new CreateTransportRouteFormCommand(transportroute));
        }

        /// <summary>
        /// Updates TransportRoute for TransportRouteForm form
        /// </summary>
        [HttpPut("/forms/transportrouteform")]
        public async Task<CreationResponseModel<Int32>> UpdateTransportRouteForm([FromBody] TransportRouteCardViewProfileDTO transportroute)
        {

            return await _mediator.Send(new UpdateTransportRouteFormCommand(transportroute));
        }

        #endregion


    }
}
