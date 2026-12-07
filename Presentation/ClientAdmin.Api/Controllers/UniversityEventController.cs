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
using Entities.Models.UniversityEvent;
using BusinessRule.UniversityEvent;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.UniversityEvent.Queries;
using Application.Modules.UniversityEvent.Commands;
using DTOs.UniversityEvent;
using DTOs.UniversityEvent.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing UniversityEvent operations
    /// </summary>
    [Route("universityevents")]
    [ApiController]
    public class UniversityEventController(IUniversityEvent context, UniversityEventRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IUniversityEvent _context = context;
        private readonly UniversityEventRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all UniversityEvent records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllUniversityEventsQuery()));
        }

        /// <summary>
        /// Gets UniversityEvent by ID
        /// </summary>
        /// <param name="id">The ID of the UniversityEvent to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUniversityEventById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetUniversityEventByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific universityevent by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetUniversityEventReferences(Int32 id)
        {
          var references = (await _context.GetUniversityEventReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered UniversityEvent data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetUniversityEvent([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetUniversityEventQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered UniversityEventListProfile data
        /// </summary>
        [HttpPost("universityeventlistprofile")]
        public async Task<IActionResult> GetUniversityEventListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetUniversityEventListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new UniversityEvent
        /// </summary>
        [HttpPost("/universityevent")]
        public async Task<IActionResult> CreateUniversityEvent([FromBody] UniversityEventModel universityevent)
        {
            return Ok(await _mediator.Send(new CreateUniversityEventCommand(universityevent)));
        }

        /// <summary>
        /// Updates a UniversityEvent
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateUniversityEvent([FromBody] UniversityEventModel universityevent)
        {
            return Ok(await _mediator.Send(new UpdateUniversityEventCommand(universityevent)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a UniversityEvent by ID
        /// </summary>
        /// <param name="id">UniversityEvent ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteUniversityEventCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("roomvenue/by-plantid/{id}")]
        public async Task<IActionResult> GetRoomVenueByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRoomVenueByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates UniversityEvent for UniversityEventForm form
        /// </summary>
        [HttpPost("/forms/universityeventform")]
        public async Task<CreationResponseModel<Int32>> CreateUniversityEventForm([FromBody] UniversityEventCardViewProfileDTO universityevent)
        {

            return await _mediator.Send(new CreateUniversityEventFormCommand(universityevent));
        }

        /// <summary>
        /// Updates UniversityEvent for UniversityEventForm form
        /// </summary>
        [HttpPut("/forms/universityeventform")]
        public async Task<CreationResponseModel<Int32>> UpdateUniversityEventForm([FromBody] UniversityEventCardViewProfileDTO universityevent)
        {

            return await _mediator.Send(new UpdateUniversityEventFormCommand(universityevent));
        }

        #endregion


    }
}
