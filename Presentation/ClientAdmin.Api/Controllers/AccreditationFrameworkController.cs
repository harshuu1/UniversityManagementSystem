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
using Entities.Models.AccreditationFramework;
using BusinessRule.AccreditationFramework;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AccreditationFramework.Queries;
using Application.Modules.AccreditationFramework.Commands;
using DTOs.AccreditationFramework;
using DTOs.AccreditationFramework.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AccreditationFramework operations
    /// </summary>
    [Route("accreditationframeworks")]
    [ApiController]
    public class AccreditationFrameworkController(IAccreditationFramework context, AccreditationFrameworkRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAccreditationFramework _context = context;
        private readonly AccreditationFrameworkRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AccreditationFramework records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAccreditationFrameworksQuery()));
        }

        /// <summary>
        /// Gets AccreditationFramework by ID
        /// </summary>
        /// <param name="id">The ID of the AccreditationFramework to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccreditationFrameworkById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAccreditationFrameworkByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific accreditationframework by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAccreditationFrameworkReferences(Int32 id)
        {
          var references = (await _context.GetAccreditationFrameworkReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AccreditationFramework data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAccreditationFramework([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAccreditationFrameworkQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AccreditationFrameworkListProfile data
        /// </summary>
        [HttpPost("accreditationframeworklistprofile")]
        public async Task<IActionResult> GetAccreditationFrameworkListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAccreditationFrameworkListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AccreditationFramework
        /// </summary>
        [HttpPost("/accreditationframework")]
        public async Task<IActionResult> CreateAccreditationFramework([FromBody] AccreditationFrameworkModel accreditationframework)
        {
            return Ok(await _mediator.Send(new CreateAccreditationFrameworkCommand(accreditationframework)));
        }

        /// <summary>
        /// Updates a AccreditationFramework
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAccreditationFramework([FromBody] AccreditationFrameworkModel accreditationframework)
        {
            return Ok(await _mediator.Send(new UpdateAccreditationFrameworkCommand(accreditationframework)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AccreditationFramework by ID
        /// </summary>
        /// <param name="id">AccreditationFramework ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAccreditationFrameworkCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AccreditationFramework for AccreditationFrameworkForm form
        /// </summary>
        [HttpPost("/forms/accreditationframeworkform")]
        public async Task<CreationResponseModel<Int32>> CreateAccreditationFrameworkForm([FromBody] AccreditationFrameworkCardViewProfileDTO accreditationframework)
        {

            return await _mediator.Send(new CreateAccreditationFrameworkFormCommand(accreditationframework));
        }

        /// <summary>
        /// Updates AccreditationFramework for AccreditationFrameworkForm form
        /// </summary>
        [HttpPut("/forms/accreditationframeworkform")]
        public async Task<CreationResponseModel<Int32>> UpdateAccreditationFrameworkForm([FromBody] AccreditationFrameworkCardViewProfileDTO accreditationframework)
        {

            return await _mediator.Send(new UpdateAccreditationFrameworkFormCommand(accreditationframework));
        }

        #endregion


    }
}
