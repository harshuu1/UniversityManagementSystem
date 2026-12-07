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
using Entities.Models.ClassTimetable;
using BusinessRule.ClassTimetable;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ClassTimetable.Queries;
using Application.Modules.ClassTimetable.Commands;
using DTOs.ClassTimetable;
using DTOs.ClassTimetable.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ClassTimetable operations
    /// </summary>
    [Route("classtimetables")]
    [ApiController]
    public class ClassTimetableController(IClassTimetable context, ClassTimetableRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IClassTimetable _context = context;
        private readonly ClassTimetableRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ClassTimetable records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllClassTimetablesQuery()));
        }

        /// <summary>
        /// Gets ClassTimetable by ID
        /// </summary>
        /// <param name="id">The ID of the ClassTimetable to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassTimetableById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetClassTimetableByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific classtimetable by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetClassTimetableReferences(Int32 id)
        {
          var references = (await _context.GetClassTimetableReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ClassTimetable data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetClassTimetable([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetClassTimetableQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ClassTimetableListProfile data
        /// </summary>
        [HttpPost("classtimetablelistprofile")]
        public async Task<IActionResult> GetClassTimetableListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetClassTimetableListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ClassTimetable
        /// </summary>
        [HttpPost("/classtimetable")]
        public async Task<IActionResult> CreateClassTimetable([FromBody] ClassTimetableModel classtimetable)
        {
            return Ok(await _mediator.Send(new CreateClassTimetableCommand(classtimetable)));
        }

        /// <summary>
        /// Updates a ClassTimetable
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateClassTimetable([FromBody] ClassTimetableModel classtimetable)
        {
            return Ok(await _mediator.Send(new UpdateClassTimetableCommand(classtimetable)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ClassTimetable by ID
        /// </summary>
        /// <param name="id">ClassTimetable ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteClassTimetableCommand(id));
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
        /// Creates ClassTimetable for ClassTimetableForm form
        /// </summary>
        [HttpPost("/forms/classtimetableform")]
        public async Task<CreationResponseModel<Int32>> CreateClassTimetableForm([FromBody] ClassTimetableCardViewProfileDTO classtimetable)
        {

            return await _mediator.Send(new CreateClassTimetableFormCommand(classtimetable));
        }

        /// <summary>
        /// Updates ClassTimetable for ClassTimetableForm form
        /// </summary>
        [HttpPut("/forms/classtimetableform")]
        public async Task<CreationResponseModel<Int32>> UpdateClassTimetableForm([FromBody] ClassTimetableCardViewProfileDTO classtimetable)
        {

            return await _mediator.Send(new UpdateClassTimetableFormCommand(classtimetable));
        }

        #endregion


    }
}
