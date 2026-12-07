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
using Entities.Models.TransportPass;
using BusinessRule.TransportPass;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TransportPass.Queries;
using Application.Modules.TransportPass.Commands;
using DTOs.TransportPass;
using DTOs.TransportPass.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TransportPass operations
    /// </summary>
    [Route("transportpasss")]
    [ApiController]
    public class TransportPassController(ITransportPass context, TransportPassRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITransportPass _context = context;
        private readonly TransportPassRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TransportPass records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTransportPasssQuery()));
        }

        /// <summary>
        /// Gets TransportPass by ID
        /// </summary>
        /// <param name="id">The ID of the TransportPass to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransportPassById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTransportPassByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific transportpass by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTransportPassReferences(Int32 id)
        {
          var references = (await _context.GetTransportPassReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TransportPass data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTransportPass([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTransportPassQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TransportPassListProfile data
        /// </summary>
        [HttpPost("transportpasslistprofile")]
        public async Task<IActionResult> GetTransportPassListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTransportPassListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TransportPass
        /// </summary>
        [HttpPost("/transportpass")]
        public async Task<IActionResult> CreateTransportPass([FromBody] TransportPassModel transportpass)
        {
            return Ok(await _mediator.Send(new CreateTransportPassCommand(transportpass)));
        }

        /// <summary>
        /// Updates a TransportPass
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTransportPass([FromBody] TransportPassModel transportpass)
        {
            return Ok(await _mediator.Send(new UpdateTransportPassCommand(transportpass)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TransportPass by ID
        /// </summary>
        /// <param name="id">TransportPass ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTransportPassCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TransportPass for TransportPassForm form
        /// </summary>
        [HttpPost("/forms/transportpassform")]
        public async Task<CreationResponseModel<Int32>> CreateTransportPassForm([FromBody] TransportPassCardViewProfileDTO transportpass)
        {

            return await _mediator.Send(new CreateTransportPassFormCommand(transportpass));
        }

        /// <summary>
        /// Updates TransportPass for TransportPassForm form
        /// </summary>
        [HttpPut("/forms/transportpassform")]
        public async Task<CreationResponseModel<Int32>> UpdateTransportPassForm([FromBody] TransportPassCardViewProfileDTO transportpass)
        {

            return await _mediator.Send(new UpdateTransportPassFormCommand(transportpass));
        }

        #endregion


    }
}
