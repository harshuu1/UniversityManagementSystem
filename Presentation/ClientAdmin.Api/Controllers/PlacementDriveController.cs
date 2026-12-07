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
using Entities.Models.PlacementDrive;
using BusinessRule.PlacementDrive;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PlacementDrive.Queries;
using Application.Modules.PlacementDrive.Commands;
using DTOs.PlacementDrive;
using DTOs.PlacementDrive.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PlacementDrive operations
    /// </summary>
    [Route("placementdrives")]
    [ApiController]
    public class PlacementDriveController(IPlacementDrive context, PlacementDriveRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPlacementDrive _context = context;
        private readonly PlacementDriveRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PlacementDrive records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPlacementDrivesQuery()));
        }

        /// <summary>
        /// Gets PlacementDrive by ID
        /// </summary>
        /// <param name="id">The ID of the PlacementDrive to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlacementDriveById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPlacementDriveByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific placementdrive by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPlacementDriveReferences(Int32 id)
        {
          var references = (await _context.GetPlacementDriveReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PlacementDrive data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPlacementDrive([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPlacementDriveQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PlacementDriveListProfile data
        /// </summary>
        [HttpPost("placementdrivelistprofile")]
        public async Task<IActionResult> GetPlacementDriveListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPlacementDriveListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PlacementDrive
        /// </summary>
        [HttpPost("/placementdrive")]
        public async Task<IActionResult> CreatePlacementDrive([FromBody] PlacementDriveModel placementdrive)
        {
            return Ok(await _mediator.Send(new CreatePlacementDriveCommand(placementdrive)));
        }

        /// <summary>
        /// Updates a PlacementDrive
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePlacementDrive([FromBody] PlacementDriveModel placementdrive)
        {
            return Ok(await _mediator.Send(new UpdatePlacementDriveCommand(placementdrive)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PlacementDrive by ID
        /// </summary>
        /// <param name="id">PlacementDrive ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePlacementDriveCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PlacementDrive for PlacementDriveForm form
        /// </summary>
        [HttpPost("/forms/placementdriveform")]
        public async Task<CreationResponseModel<Int32>> CreatePlacementDriveForm([FromBody] PlacementDriveCardViewProfileDTO placementdrive)
        {

            return await _mediator.Send(new CreatePlacementDriveFormCommand(placementdrive));
        }

        /// <summary>
        /// Updates PlacementDrive for PlacementDriveForm form
        /// </summary>
        [HttpPut("/forms/placementdriveform")]
        public async Task<CreationResponseModel<Int32>> UpdatePlacementDriveForm([FromBody] PlacementDriveCardViewProfileDTO placementdrive)
        {

            return await _mediator.Send(new UpdatePlacementDriveFormCommand(placementdrive));
        }

        #endregion


    }
}
