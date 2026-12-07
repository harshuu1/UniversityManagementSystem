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
using Entities.Models.SystemNotification;
using BusinessRule.SystemNotification;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.SystemNotification.Queries;
using Application.Modules.SystemNotification.Commands;
using DTOs.SystemNotification;
using DTOs.SystemNotification.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing SystemNotification operations
    /// </summary>
    [Route("systemnotifications")]
    [ApiController]
    public class SystemNotificationController(ISystemNotification context, SystemNotificationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISystemNotification _context = context;
        private readonly SystemNotificationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all SystemNotification records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllSystemNotificationsQuery()));
        }

        /// <summary>
        /// Gets SystemNotification by ID
        /// </summary>
        /// <param name="id">The ID of the SystemNotification to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSystemNotificationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetSystemNotificationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific systemnotification by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetSystemNotificationReferences(Int32 id)
        {
          var references = (await _context.GetSystemNotificationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered SystemNotification data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetSystemNotification([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSystemNotificationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered SystemNotificationListProfile data
        /// </summary>
        [HttpPost("systemnotificationlistprofile")]
        public async Task<IActionResult> GetSystemNotificationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSystemNotificationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new SystemNotification
        /// </summary>
        [HttpPost("/systemnotification")]
        public async Task<IActionResult> CreateSystemNotification([FromBody] SystemNotificationModel systemnotification)
        {
            return Ok(await _mediator.Send(new CreateSystemNotificationCommand(systemnotification)));
        }

        /// <summary>
        /// Updates a SystemNotification
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateSystemNotification([FromBody] SystemNotificationModel systemnotification)
        {
            return Ok(await _mediator.Send(new UpdateSystemNotificationCommand(systemnotification)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a SystemNotification by ID
        /// </summary>
        /// <param name="id">SystemNotification ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteSystemNotificationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates SystemNotification for SystemNotificationForm form
        /// </summary>
        [HttpPost("/forms/systemnotificationform")]
        public async Task<CreationResponseModel<Int32>> CreateSystemNotificationForm([FromBody] SystemNotificationCardViewProfileDTO systemnotification)
        {

            return await _mediator.Send(new CreateSystemNotificationFormCommand(systemnotification));
        }

        /// <summary>
        /// Updates SystemNotification for SystemNotificationForm form
        /// </summary>
        [HttpPut("/forms/systemnotificationform")]
        public async Task<CreationResponseModel<Int32>> UpdateSystemNotificationForm([FromBody] SystemNotificationCardViewProfileDTO systemnotification)
        {

            return await _mediator.Send(new UpdateSystemNotificationFormCommand(systemnotification));
        }

        #endregion


    }
}
