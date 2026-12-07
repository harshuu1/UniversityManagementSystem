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
using Entities.Models.RoomVenue;
using BusinessRule.RoomVenue;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.RoomVenue.Queries;
using Application.Modules.RoomVenue.Commands;
using DTOs.RoomVenue;
using DTOs.RoomVenue.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing RoomVenue operations
    /// </summary>
    [Route("roomvenues")]
    [ApiController]
    public class RoomVenueController(IRoomVenue context, RoomVenueRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IRoomVenue _context = context;
        private readonly RoomVenueRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all RoomVenue records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllRoomVenuesQuery()));
        }

        /// <summary>
        /// Gets RoomVenue by ID
        /// </summary>
        /// <param name="id">The ID of the RoomVenue to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomVenueById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRoomVenueByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific roomvenue by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetRoomVenueReferences(Int32 id)
        {
          var references = (await _context.GetRoomVenueReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered RoomVenue data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetRoomVenue([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRoomVenueQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered RoomVenueListProfile data
        /// </summary>
        [HttpPost("roomvenuelistprofile")]
        public async Task<IActionResult> GetRoomVenueListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRoomVenueListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new RoomVenue
        /// </summary>
        [HttpPost("/roomvenue")]
        public async Task<IActionResult> CreateRoomVenue([FromBody] RoomVenueModel roomvenue)
        {
            return Ok(await _mediator.Send(new CreateRoomVenueCommand(roomvenue)));
        }

        /// <summary>
        /// Updates a RoomVenue
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateRoomVenue([FromBody] RoomVenueModel roomvenue)
        {
            return Ok(await _mediator.Send(new UpdateRoomVenueCommand(roomvenue)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a RoomVenue by ID
        /// </summary>
        /// <param name="id">RoomVenue ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteRoomVenueCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates RoomVenue for RoomVenueForm form
        /// </summary>
        [HttpPost("/forms/roomvenueform")]
        public async Task<CreationResponseModel<Int32>> CreateRoomVenueForm([FromBody] RoomVenueCardViewProfileDTO roomvenue)
        {

            return await _mediator.Send(new CreateRoomVenueFormCommand(roomvenue));
        }

        /// <summary>
        /// Updates RoomVenue for RoomVenueForm form
        /// </summary>
        [HttpPut("/forms/roomvenueform")]
        public async Task<CreationResponseModel<Int32>> UpdateRoomVenueForm([FromBody] RoomVenueCardViewProfileDTO roomvenue)
        {

            return await _mediator.Send(new UpdateRoomVenueFormCommand(roomvenue));
        }

        #endregion


    }
}
