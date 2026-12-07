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
using Entities.Models.HostelRoomAllocation;
using BusinessRule.HostelRoomAllocation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HostelRoomAllocation.Queries;
using Application.Modules.HostelRoomAllocation.Commands;
using DTOs.HostelRoomAllocation;
using DTOs.HostelRoomAllocation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HostelRoomAllocation operations
    /// </summary>
    [Route("hostelroomallocations")]
    [ApiController]
    public class HostelRoomAllocationController(IHostelRoomAllocation context, HostelRoomAllocationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHostelRoomAllocation _context = context;
        private readonly HostelRoomAllocationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HostelRoomAllocation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHostelRoomAllocationsQuery()));
        }

        /// <summary>
        /// Gets HostelRoomAllocation by ID
        /// </summary>
        /// <param name="id">The ID of the HostelRoomAllocation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHostelRoomAllocationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHostelRoomAllocationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hostelroomallocation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHostelRoomAllocationReferences(Int32 id)
        {
          var references = (await _context.GetHostelRoomAllocationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HostelRoomAllocation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHostelRoomAllocation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHostelRoomAllocationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HostelRoomAllocationListProfile data
        /// </summary>
        [HttpPost("hostelroomallocationlistprofile")]
        public async Task<IActionResult> GetHostelRoomAllocationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHostelRoomAllocationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HostelRoomAllocation
        /// </summary>
        [HttpPost("/hostelroomallocation")]
        public async Task<IActionResult> CreateHostelRoomAllocation([FromBody] HostelRoomAllocationModel hostelroomallocation)
        {
            return Ok(await _mediator.Send(new CreateHostelRoomAllocationCommand(hostelroomallocation)));
        }

        /// <summary>
        /// Updates a HostelRoomAllocation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHostelRoomAllocation([FromBody] HostelRoomAllocationModel hostelroomallocation)
        {
            return Ok(await _mediator.Send(new UpdateHostelRoomAllocationCommand(hostelroomallocation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HostelRoomAllocation by ID
        /// </summary>
        /// <param name="id">HostelRoomAllocation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHostelRoomAllocationCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("hostelbuilding/by-plantid/{id}")]
        public async Task<IActionResult> GetHostelBuildingByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHostelBuildingByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates HostelRoomAllocation for HostelRoomAllocationForm form
        /// </summary>
        [HttpPost("/forms/hostelroomallocationform")]
        public async Task<CreationResponseModel<Int32>> CreateHostelRoomAllocationForm([FromBody] HostelRoomAllocationCardViewProfileDTO hostelroomallocation)
        {

            return await _mediator.Send(new CreateHostelRoomAllocationFormCommand(hostelroomallocation));
        }

        /// <summary>
        /// Updates HostelRoomAllocation for HostelRoomAllocationForm form
        /// </summary>
        [HttpPut("/forms/hostelroomallocationform")]
        public async Task<CreationResponseModel<Int32>> UpdateHostelRoomAllocationForm([FromBody] HostelRoomAllocationCardViewProfileDTO hostelroomallocation)
        {

            return await _mediator.Send(new UpdateHostelRoomAllocationFormCommand(hostelroomallocation));
        }

        #endregion


    }
}
